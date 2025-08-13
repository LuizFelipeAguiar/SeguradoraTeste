using ContratacaoService.Domain;

namespace ContratacaoService.Application.Interface.Services;

public interface IContratacaoService
{
    Task<Contratacao> ContratarProposta(Guid propostaId);
    Task<Contratacao?> ObterContratacao(Guid id);
    Task<IEnumerable<Contratacao>> ListarContratacoes();
}