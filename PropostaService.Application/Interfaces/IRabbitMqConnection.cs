using RabbitMQ.Client;

namespace PropostaService.Application.Interfaces
{
    public interface IRabbitMqConnection : IDisposable
    {
        IModel CreateModel();
        bool IsConnected { get; }
    }
}
