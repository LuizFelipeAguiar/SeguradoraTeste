using PropostaService.Domain.Entities;


namespace PropostaService.Domain.Interfaces
{
    public interface IPropostaRepository
    {
        Task<Proposta> CriarProposta(Proposta proposta);

        Task<IEnumerable<Proposta>> ObterTodasPropostas();
        Task<Proposta?> ObterPropostaPorId(Guid id);

        Task AtualizarProposta(Proposta proposta);
    }
}