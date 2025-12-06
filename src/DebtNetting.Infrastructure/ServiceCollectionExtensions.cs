using DebtNetting.Application.Infrastructure;
using DebtNetting.Application.Services;
using DebtNetting.Domain.Services;
using DebtNetting.Infrastructure.FileIO;
using Microsoft.Extensions.DependencyInjection;

namespace DebtNetting.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDebtNettingInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<INettingCalculator, NettingCalculator>();
        services.AddSingleton<INettingService, NettingService>();
        services.AddSingleton<IClaimsFileService, CsvClaimsFileService>();
        services.AddSingleton<ISettlementsFileService, CsvClaimsFileService>();

        return services;
    }
}
