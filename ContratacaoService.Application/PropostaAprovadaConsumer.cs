using ContratacaoService.Application.Interface.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ContratacaoService.Infrastructure.Services
{
    public class PropostaAprovadaMessage
    {
        public Guid PropostaId { get; set; }
        public string NomeCliente { get; set; }
        public string DocumentoCliente { get; set; }
        public decimal ValorSeguro { get; set; }
        public DateTime DataAprovacao { get; set; }
    }

    public class RabbitMqConfig
    {
        public string HostName { get; set; } = "rabbitmq"; // Alterado para nome do serviço
        public string QueueName { get; set; } = "propostas_aprovadas";
        public string ExchangeName { get; set; } = "proposta-exchange";
        public string RoutingKey { get; set; } = "propostas_aprovadas";
        public int Port { get; set; } = 5672;
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
        public int MaxRetryAttempts { get; set; } = 15;
        public int RetryDelayMs { get; set; } = 5000;
    }

    public class PropostaAprovadaConsumer : BackgroundService
    {
        private readonly RabbitMqConfig _rabbitConfig;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PropostaAprovadaConsumer> _logger;

        private IConnection _connection;
        private IModel _channel;
        private bool _disposed = false;
        private readonly object _lock = new object();

        public PropostaAprovadaConsumer(
            RabbitMqConfig rabbitConfig,
            IServiceProvider serviceProvider,
            ILogger<PropostaAprovadaConsumer> logger)
        {
            _rabbitConfig = rabbitConfig;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 Iniciando Consumer RabbitMQ...");

            var maxRetries = _rabbitConfig.MaxRetryAttempts;
            var retryCount = 0;

            while (retryCount < maxRetries && !stoppingToken.IsCancellationRequested)
            {
                try
                {
                    ConnectAndConsume();
                    _logger.LogInformation("✅ Conectado com sucesso ao RabbitMQ após {RetryCount} tentativas", retryCount);
                    break;
                }
                catch (BrokerUnreachableException ex)
                {
                    retryCount++;
                    _logger.LogWarning("❌ Tentativa {RetryCount}/{MaxRetries} falhou: {Message}",
                        retryCount, maxRetries, ex.Message);

                    if (retryCount >= maxRetries)
                    {
                        _logger.LogError("🚫 Não foi possível conectar com RabbitMQ após {MaxRetries} tentativas", maxRetries);
                        throw;
                    }

                    _logger.LogInformation("⏳ Aguardando {DelayMs}ms antes da próxima tentativa...", _rabbitConfig.RetryDelayMs);
                    await Task.Delay(_rabbitConfig.RetryDelayMs, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "💥 Erro inesperado ao conectar com RabbitMQ");
                    throw;
                }
            }

            // Aguarda até o cancellation token
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private void ConnectAndConsume()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _rabbitConfig.HostName,
                Port = _rabbitConfig.Port,
                UserName = _rabbitConfig.UserName,
                Password = _rabbitConfig.Password,
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
            };

            _connection = factory.CreateConnection();
            _connection.ConnectionShutdown += OnConnectionShutdown;
            _connection.CallbackException += OnCallbackException;

            _channel = _connection.CreateModel();

            // 🔥 DECLARAR EXCHANGE, QUEUE E BINDING
            _channel.ExchangeDeclare(
                exchange: _rabbitConfig.ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false
            );

            _channel.QueueDeclare(
                queue: _rabbitConfig.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            _channel.QueueBind(
                queue: _rabbitConfig.QueueName,
                exchange: _rabbitConfig.ExchangeName,
                routingKey: _rabbitConfig.RoutingKey
            );

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    _logger.LogInformation("📩 Mensagem recebida: {Message}", message);

                    var proposta = JsonSerializer.Deserialize<PropostaAprovadaMessage>(message);

                    if (proposta == null)
                    {
                        _logger.LogError("❌ Mensagem inválida recebida");
                        _channel.BasicNack(ea.DeliveryTag, false, false);
                        return;
                    }

                    using var scope = _serviceProvider.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IContratacaoService>();

                    _logger.LogInformation("📋 Processando proposta: {PropostaId}", proposta.PropostaId);
                    await service.ContratarProposta(proposta.PropostaId);

                    _channel.BasicAck(ea.DeliveryTag, false);
                    _logger.LogInformation("✅ Proposta processada com sucesso: {PropostaId}", proposta.PropostaId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Erro ao processar mensagem");
                    _channel.BasicNack(ea.DeliveryTag, false, true); // Requeue a mensagem
                }
            };

            _channel.BasicConsume(
                queue: _rabbitConfig.QueueName,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation("🎯 Consumer iniciado e aguardando mensagens na queue: {QueueName}", _rabbitConfig.QueueName);
        }

        private void OnConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            _logger.LogWarning("🔌 Conexão RabbitMQ encerrada: {ReplyText}", e.ReplyText);
        }

        private void OnCallbackException(object sender, CallbackExceptionEventArgs e)
        {
            _logger.LogError(e.Exception, "⚡ Exceção no callback RabbitMQ");
        }

        public override void Dispose()
        {
            if (_disposed) return;

            _disposed = true;

            _channel?.Close();
            _channel?.Dispose();

            _connection?.Close();
            _connection?.Dispose();

            base.Dispose();

            _logger.LogInformation("🛑 Consumer RabbitMQ finalizado");
        }
    }
}