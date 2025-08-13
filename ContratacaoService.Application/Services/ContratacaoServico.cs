using ContratacaoService.Application.Interface.Services;

using ContratacaoService.Domain.Interfaces;
using ContratacaoService.Domain;

namespace ContratacaoService.Application.Services;

public class ContratacaoServico : IContratacaoService
{
    private readonly IContratacaoRepository _repository;
    

    public ContratacaoServico(
        IContratacaoRepository repository
        )
    {
        _repository = repository;
        
    }

    public async Task<Contratacao> ContratarProposta(Guid propostaId)
    {
        
        var contratacao = new Contratacao(propostaId);
        return await _repository.Adicionar(contratacao);
    }

    public async Task<Contratacao?> ObterContratacao(Guid id)
    {
        return await _repository.ObterPorId(id);
    }
    public async Task<IEnumerable<Contratacao>> ListarContratacoes()
    {
        return await _repository.ListarTodas();
    }
}