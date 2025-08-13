using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure.Data;

namespace PropostaService.Infrastructure.Repository;

public class PropostaRepository : IPropostaRepository
{
    private readonly PropostaDbContext _context;

    public PropostaRepository(PropostaDbContext context)
    {
        _context = context;
    }

    public async Task<Proposta> CriarProposta(Proposta proposta)
    {

        await _context.Propostas.AddAsync(proposta);
        await _context.SaveChangesAsync();
        return proposta;
    }

    public async Task<IEnumerable<Proposta>> ObterTodasPropostas()
    {
        return await _context.Propostas.ToListAsync();
    }

    public async Task<Proposta?> ObterPropostaPorId(Guid id)
    {
        return await _context.Propostas.FindAsync(id);
    }

    public async Task AtualizarProposta(Proposta proposta)
    {
        _context.Propostas.Update(proposta);
        await _context.SaveChangesAsync();
    }

  

 

   
}