using ContratacaoService.Application.Interface.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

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
        public string HostName { get; set; } = "localhost";
        public string QueueName { get; set; } = "propostas_aprovadas";
        public int Port { get; set; } = 5672;
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
    }

    public class PropostaAprovadaConsumer : BackgroundService
    {
        private readonly RabbitMqConfig _rabbitConfig;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PropostaAprovadaConsumer> _logger;

        private IConnection _connection;
        private IModel _channel;

        public PropostaAprovadaConsumer(
            RabbitMqConfig rabbitConfig,
            IServiceProvider serviceProvider,
            ILogger<PropostaAprovadaConsumer> logger)
        {
            _rabbitConfig = rabbitConfig;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ConnectAndConsume();
            return Task.CompletedTask;
        }

        private void ConnectAndConsume()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _rabbitConfig.HostName,
                Port = _rabbitConfig.Port,
                UserName = _rabbitConfig.UserName,
                Password = _rabbitConfig.Password
            };

            _connection = factory.CreateConnection();
            _connection.ConnectionShutdown += OnConnectionShutdown;

            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: _rabbitConfig.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    _logger.LogInformation("Mensagem recebida: {Message}", message);

                    var proposta = JsonSerializer.Deserialize<PropostaAprovadaMessage>(message);

                    using var scope = _serviceProvider.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IContratacaoService>();
                    await service.ContratarProposta(proposta.PropostaId);

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem");
                    _channel.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(
                queue: _rabbitConfig.QueueName,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation("Consumer iniciado e aguardando mensagens...");
        }

        private void OnConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            _logger.LogWarning("Conexão RabbitMQ foi encerrada: {Reason}", e.ReplyText);
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
