using PropostaService.Domain.Entities;

namespace PropostaService.Application.Interfaces;

public interface IServicoProposta
{
    Task<Proposta> CriarProposta(string nomeCliente, string documentoCliente, long? valorSeguro);
    Task<IEnumerable<Proposta>> ObterTodasPropostas();
    Task<Proposta?> ObterPropostaPorId(Guid id);
    Task AprovarProposta(Guid id);
    Task RejeitarProposta(Guid id);
}