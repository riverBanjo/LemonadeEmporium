using LemonadeEmporium.Application.Abstractions;
using LemonadeEmporium.Infrastructure.Persistence;
using LemonadeEmporium.Infrastructure.Repositories;
using LemonadeEmporium.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LemonadeEmporium.Infrastructure.DI;

public static class InfrastructureServiceCollection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register DbContext
        var useInMemoryDatabase = configuration.GetValue<bool>("UseInMemoryDatabase", true);
        
        if (useInMemoryDatabase)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("LemonadeEmporiumDb"));
        }
        else
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(connectionString));
        }

        // Register repositories
        services.AddScoped<IOrderRepository, EfOrderRepository>();

        // Register event publishers with feature flag
        var useServiceBus = configuration.GetValue<bool>("UseServiceBusEvents", false);
        
        if (useServiceBus)
        {
            services.Configure<ServiceBusOptions>(
                configuration.GetSection("ServiceBus"));
            services.AddSingleton<IOrderEventsPublisher, ServiceBusOrderEventsPublisher>();
        }
        else
        {
            services.AddScoped<IOrderEventsPublisher, InMemoryOrderEventsPublisher>();
        }

        return services;
    }
}
