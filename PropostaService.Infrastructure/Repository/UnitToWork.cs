using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure.Data;

namespace PropostaService.Infrastructure.Repository;

// sealed significa que nenhuma outra classe poderá herdar desta
// readonly significa que a variável somente poderá ser setada pelo construtor
public sealed class UnitToWork : IDisposable, IUnitToWork
{
    private readonly PropostaDbContext _context;
    private bool _disposed;

    public UnitToWork(PropostaDbContext context)
    {
        _context = context;
    }

    public async Task Commit()
    {
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        Dispose(true);
    }

    private void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _context.Dispose();
        }

        _disposed = true;
    }
}
