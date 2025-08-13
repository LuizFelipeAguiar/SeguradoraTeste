namespace ContratacaoService.Domain.Interfaces;

public interface IContratacaoRepository
{
    Task<Contratacao> Adicionar(Contratacao contratacao);
    Task<Contratacao?> ObterPorId(Guid id);
    Task<IEnumerable<Contratacao>> ListarTodas();
}