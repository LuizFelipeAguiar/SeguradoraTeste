using Microsoft.Extensions.Configuration;
using PropostaService.Application.Interfaces;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;


using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace PropostaService.Application.Services
{
    public class ServicoProposta : IServicoProposta, IDisposable
    {
        private readonly IPropostaRepository _propostaRepository;
        private readonly IRabbitMqConnection _rabbitMqConnection;
        private readonly string _rabbitMQExchange;
        private readonly string _rabbitMQRoutingKey;

        public ServicoProposta(
            IPropostaRepository propostaRepository,
            IRabbitMqConnection rabbitMqConnection,
            IConfiguration configuration)
        {
            _propostaRepository = propostaRepository;
            _rabbitMqConnection = rabbitMqConnection;

            _rabbitMQExchange = configuration["RabbitMQ:ExchangeName"] ?? "proposta-exchange";
            _rabbitMQRoutingKey = configuration["RabbitMQ:RoutingKey"] ?? "propostas_aprovadas";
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
            proposta.Aprovar();
            await _propostaRepository.AtualizarProposta(proposta);

            // Publica no RabbitMQ
            PublicarEventoProposta(proposta, "Aprovada");
        }

        public async Task RejeitarProposta(Guid id)
        {
            var proposta = await _propostaRepository.ObterPropostaPorId(id);
            proposta.Rejeitar();
            await _propostaRepository.AtualizarProposta(proposta);

            // Publica no RabbitMQ
            PublicarEventoProposta(proposta, "Rejeitada");
        }

        private void PublicarEventoProposta(Proposta proposta, string status)
        {
            using var channel = _rabbitMqConnection.CreateModel();

            channel.ExchangeDeclare(
                exchange: _rabbitMQExchange,
                type: ExchangeType.Direct,
                durable: true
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

            channel.BasicPublish(
                exchange: _rabbitMQExchange,
                routingKey: _rabbitMQRoutingKey,
                basicProperties: null,
                body: body
            );
        }

        public void Dispose()
        {
            // Como o IRabbitMqConnection é Singleton, não fechamos aqui
            GC.SuppressFinalize(this);
        }
    }
}
