using RabbitMQ.Client;
using PropostaService.Application.Interfaces;

namespace PropostaService.Infrastructure.Messaging
{
    public class RabbitMqConnection : IRabbitMqConnection, IDisposable
    {
        private readonly IConnection _connection;

        public RabbitMqConnection()
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            _connection = factory.CreateConnection();
        }

        // O nome aqui precisa ser "CreateModel" exatamente, para implementar a interface
        public IModel CreateModel()
        {
            return _connection.CreateModel();
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
