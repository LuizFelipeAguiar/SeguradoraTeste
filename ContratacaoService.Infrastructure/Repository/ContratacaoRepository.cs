using ContratacaoService.Domain;
using ContratacaoService.Domain.Interfaces;
using ContratacaoService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace ContratacaoService.Infrastructure.Repository;

public class ContratacaoRepository : IContratacaoRepository
{
    private readonly ContratacaoDbContext _context;

    public ContratacaoRepository(ContratacaoDbContext context)
    {
        _context = context;
    }

    public async Task<Contratacao> Adicionar(Contratacao contratacao)
    {
        await _context.Contracao.AddAsync(contratacao);
        await _context.SaveChangesAsync();
        return contratacao;
    }

    public async Task<IEnumerable<Contratacao>> ListarTodas()
    {
        return await _context.Contracao.ToListAsync();
    }

    public async Task<Contratacao?> ObterPorId(Guid id)
    {
        return await _context.Contracao.FindAsync(id);
    }
}