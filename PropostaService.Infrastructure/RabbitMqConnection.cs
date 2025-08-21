using Microsoft.Extensions.Logging;
using PropostaService.Application.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;
using System;

namespace PropostaService.Infrastructure.Messaging
{
    public class RabbitMqConnection : IRabbitMqConnection, IDisposable
    {
        private readonly IConnectionFactory _connectionFactory;
        private readonly ILogger<RabbitMqConnection> _logger;
        private IConnection _connection;
        private bool _disposed;
        private readonly object _lock = new object();
        private bool _initializationAttempted = false;

        public RabbitMqConnection(IConnectionFactory connectionFactory, ILogger<RabbitMqConnection> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;

            // Não tenta conectar no construtor - apenas lazy quando necessário
            _logger.LogInformation("RabbitMqConnection criado (conexão lazy)");
        }

        public IModel CreateModel()
        {
            if (!IsConnected)
            {
                ConnectWithRetry();
            }

            if (_connection == null)
            {
                throw new InvalidOperationException("Não foi possível estabelecer conexão com RabbitMQ");
            }

            return _connection.CreateModel();
        }

        public bool IsConnected => _connection != null && _connection.IsOpen && !_disposed;

        private void ConnectWithRetry(int maxRetries = 15, int delayMs = 5000)
        {
            lock (_lock)
            {
                if (IsConnected) return;

                if (!_initializationAttempted)
                {
                    _logger.LogInformation("Iniciando tentativa de conexão com RabbitMQ...");
                    _initializationAttempted = true;
                }

                for (int i = 0; i < maxRetries; i++)
                {
                    try
                    {
                        _logger.LogInformation("Tentativa {Attempt}/{MaxRetries} de conexão com RabbitMQ...",
                            i + 1, maxRetries);

                        _connection = _connectionFactory.CreateConnection();
                        _connection.ConnectionShutdown += OnConnectionShutdown;
                        _connection.CallbackException += OnCallbackException;

                        _logger.LogInformation("✅ Conectado ao RabbitMQ com sucesso na tentativa {Attempt}", i + 1);
                        return;
                    }
                    catch (BrokerUnreachableException ex)
                    {
                        _logger.LogWarning("❌ Falha na tentativa {Attempt}/{MaxRetries}: {Message}",
                            i + 1, maxRetries, ex.Message);

                        if (i == maxRetries - 1)
                        {
                            _logger.LogError("🚫 Não foi possível conectar ao RabbitMQ após {MaxRetries} tentativas", maxRetries);
                            throw;
                        }

                        _logger.LogInformation("⏳ Aguardando {DelayMs}ms antes da próxima tentativa...", delayMs);
                        System.Threading.Thread.Sleep(delayMs);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erro inesperado ao conectar com RabbitMQ");
                        throw;
                    }
                }
            }
        }

        private void OnConnectionShutdown(object sender, ShutdownEventArgs e)
        {
            _logger.LogWarning("Conexão RabbitMQ encerrada: {ReplyText}", e.ReplyText);
        }

        private void OnCallbackException(object sender, CallbackExceptionEventArgs e)
        {
            _logger.LogError(e.Exception, "Exceção no callback RabbitMQ");
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _connection?.Close();
            _connection?.Dispose();
            _logger.LogInformation("Conexão RabbitMQ finalizada");
        }
    }
}