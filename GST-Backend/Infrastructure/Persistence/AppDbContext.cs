using GSTRecon.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GSTRecon.Infrastructure;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<GstInvoice> GstInvoices => Set<GstInvoice>();
}
