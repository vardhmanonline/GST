using GSTRecon.Application.Interfaces;
using GSTRecon.Infrastructure.Jobs;
using GSTRecon.Infrastructure.Persistence;
using GSTRecon.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GSTRecon.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IInvoiceFileParserService, InvoiceFileParserService>();
        services.AddScoped<IBackgroundJobScheduler, HangfireBackgroundJobScheduler>();
        services.AddScoped<IReconciliationProcessingJob, ReconciliationProcessingJob>();
        return services;
    }
}
