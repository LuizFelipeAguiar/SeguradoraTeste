using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PropostaService.Application.Interfaces;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PropostaService.Application.Services
{
    public class ServicoProposta : IServicoProposta, IDisposable
    {
        private readonly IPropostaRepository _propostaRepository;
        private readonly IRabbitMqConnection _rabbitMqConnection;
        private readonly ILogger<ServicoProposta> _logger;
        private readonly string _rabbitMQExchange;
        private readonly string _rabbitMQRoutingKey;
        private readonly int _maxRetryAttempts;
        private readonly int _retryDelayMs;

        public ServicoProposta(
            IPropostaRepository propostaRepository,
            IRabbitMqConnection rabbitMqConnection,
            IConfiguration configuration,
            ILogger<ServicoProposta> logger)
        {
            _propostaRepository = propostaRepository;
            _rabbitMqConnection = rabbitMqConnection;
            _logger = logger;

            _rabbitMQExchange = configuration["RabbitMQ:ExchangeName"] ?? "proposta-exchange";
            _rabbitMQRoutingKey = configuration["RabbitMQ:RoutingKey"] ?? "propostas_aprovadas";

            // Usando método auxiliar para evitar GetValue()
            _maxRetryAttempts = GetConfigValue(configuration, "RabbitMQ:MaxRetryAttempts", 5);
            _retryDelayMs = GetConfigValue(configuration, "RabbitMQ:RetryDelayMs", 3000);
        }

        public async Task<Proposta> CriarProposta(string nomeCliente, string documentoCliente, long? valorSeguro)
        {
            var proposta = new Proposta(nomeCliente, documentoCliente, valorSeguro);
            return await _propostaRepository.CriarProposta(proposta);
        }

        public async Task<IEnumerable<Proposta>> ObterTodasPropostas()
        {
            return await _propostaRepository.ObterTodasPropostas();
        }

        public async Task<Proposta?> ObterPropostaPorId(Guid id)
        {
            return await _propostaRepository.ObterPropostaPorId(id);
        }

        public async Task AprovarProposta(Guid id)
        {
            var proposta = await _propostaRepository.ObterPropostaPorId(id);
            if (proposta == null)
            {
                throw new ArgumentException($"Proposta com ID {id} não encontrada");
            }

            proposta.Aprovar();
            await _propostaRepository.AtualizarProposta(proposta);

            // Publica no RabbitMQ com retry (não bloqueante)
            _ = Task.Run(() => PublicarEventoPropostaComRetry(proposta, "Aprovada"));
        }

        public async Task RejeitarProposta(Guid id)
        {
            var proposta = await _propostaRepository.ObterPropostaPorId(id);
            if (proposta == null)
            {
                throw new ArgumentException($"Proposta com ID {id} não encontrada");
            }

            proposta.Rejeitar();
            await _propostaRepository.AtualizarProposta(proposta);

            // Publica no RabbitMQ com retry (não bloqueante)
            _ = Task.Run(() => PublicarEventoPropostaComRetry(proposta, "Rejeitada"));
        }

        private async Task PublicarEventoPropostaComRetry(Proposta proposta, string status)
        {
            for (int attempt = 1; attempt <= _maxRetryAttempts; attempt++)
            {
                try
                {
                    PublicarEventoProposta(proposta, status);
                    _logger.LogInformation("✅ Evento publicado com sucesso: Proposta {PropostaId} - {Status}",
                        proposta.Id, status);
                    return;
                }
                catch (BrokerUnreachableException ex)
                {
                    _logger.LogWarning(ex, "❌ Tentativa {Attempt}/{MaxAttempts} falhou: RabbitMQ indisponível",
                        attempt, _maxRetryAttempts);

                    if (attempt == _maxRetryAttempts)
                    {
                        _logger.LogWarning("⚠️  Evento não publicado após {MaxRetries} tentativas (RabbitMQ offline)",
                            _maxRetryAttempts);
                        return;
                    }

                    _logger.LogInformation("⏳ Aguardando {DelayMs}ms antes da próxima tentativa...", _retryDelayMs);
                    await Task.Delay(_retryDelayMs);
                }
                catch (InvalidOperationException ex) when (ex.Message.Contains("Não foi possível estabelecer conexão"))
                {
                    _logger.LogWarning("❌ Tentativa {Attempt}/{MaxAttempts} falhou: {Message}",
                        attempt, _maxRetryAttempts, ex.Message);

                    if (attempt == _maxRetryAttempts)
                    {
                        _logger.LogWarning("⚠️  Evento não publicado (RabbitMQ indisponível), mas operação continuou");
                        return;
                    }

                    await Task.Delay(_retryDelayMs);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Erro inesperado ao publicar evento");
                    return;
                }
            }
        }

        private void PublicarEventoProposta(Proposta proposta, string status)
        {
            try
            {
                using var channel = _rabbitMqConnection.CreateModel();

                // 1. Declarar exchange
                channel.ExchangeDeclare(
                    exchange: _rabbitMQExchange,
                    type: ExchangeType.Direct,
                    durable: true,
                    autoDelete: false
                );

                // 2. Declarar queue
                channel.QueueDeclare(
                    queue: _rabbitMQRoutingKey, // Usar mesmo nome para queue e routing key
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                );

                // 3. Fazer binding
                channel.QueueBind(
                    queue: _rabbitMQRoutingKey,
                    exchange: _rabbitMQExchange,
                    routingKey: _rabbitMQRoutingKey
                );

                var mensagem = JsonSerializer.Serialize(new
                {
                    PropostaId = proposta.Id,
                    proposta.NomeCliente,
                    proposta.DocumentoCliente,
                    proposta.ValorSeguro,
                    Status = status,
                    DataEvento = DateTime.UtcNow
                });

                var body = Encoding.UTF8.GetBytes(mensagem);

                // 4. Publicar mensagem
                channel.BasicPublish(
                    exchange: _rabbitMQExchange,
                    routingKey: _rabbitMQRoutingKey,
                    basicProperties: null,
                    body: body
                );

                _logger.LogInformation("✅ Mensagem publicada e roteada: {Message}", mensagem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao publicar evento");
                throw;
            }
        }

        private int GetConfigValue(IConfiguration configuration, string key, int defaultValue)
        {
            var value = configuration[key];
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return defaultValue;
        }

        public void Dispose()
        {
            // Como o IRabbitMqConnection é Singleton, não fechamos aqui
            GC.SuppressFinalize(this);
        }
    }
}