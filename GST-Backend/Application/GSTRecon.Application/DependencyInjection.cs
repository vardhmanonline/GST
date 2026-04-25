using FluentValidation;
using GSTRecon.Application.DTOs;
using GSTRecon.Application.Interfaces;
using GSTRecon.Application.Services;
using GSTRecon.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace GSTRecon.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IReconciliationService, ReconciliationService>();
        services.AddScoped<IReconciliationEngineService, ReconciliationEngineService>();
        services.AddScoped<IValidator<UploadReconciliationRequestDto>, UploadReconciliationRequestValidator>();
        return services;
    }
}
