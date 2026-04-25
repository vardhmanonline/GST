using GSTRecon.Application.Interfaces;
using GSTRecon.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GSTRecon.Infrastructure.Repositories;

public sealed class ReconciliationRepository : IReconciliationRepository
{
    private readonly AppDbContext _dbContext;

    public ReconciliationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<GstInvoice>> GetInvoicesAsync(int skip, int take, CancellationToken cancellationToken)
    {
        return await _dbContext.GstInvoices
            .AsNoTracking()
            .OrderByDescending(x => x.InvoiceDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return _dbContext.GstInvoices.CountAsync(cancellationToken);
    }
}
