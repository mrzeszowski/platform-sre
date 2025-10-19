using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Platform.Infrastructure;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddInfrastructure<TDbContext>(this IServiceCollection services, IConfiguration configuration) 
        where TDbContext : DbContext
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<TDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<DbContext>(sp => sp.GetRequiredService<TDbContext>());
        
        return services;
    }
    
    public static IServiceCollection AddRepository<TAggregate>(this IServiceCollection services)
        where TAggregate : AggregateRoot
    {
        services.AddScoped<IRepository<TAggregate>, EfRepository<TAggregate>>();
        return services;
    }
}