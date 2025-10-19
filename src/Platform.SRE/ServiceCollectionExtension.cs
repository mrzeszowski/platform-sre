using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Platform.Infrastructure;
using Platform.Infrastructure.Abstractions;
using Platform.SRE.ErrorBudgets;
using Platform.SRE.ErrorBudgets.Commands;

namespace Platform.SRE;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddSre(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure<AppContext>(configuration);
        services.AddRepository<ErrorBudgetWindow>();

        services.AddScoped<ICommandHandler<OpenErrorBudgetWindow>, OpenErrorBudgetWindowHandler>();
        services.AddScoped<ICommandHandler<CloseErrorBudgetWindow>, CloseErrorBudgetWindowHandler>();
        return services;
    }
}