using FluentValidation;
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
        services.AddScoped<IValidator<DTOs.UploadReconciliationRequestDto>, UploadReconciliationRequestValidator>();
        return services;
    }
}
