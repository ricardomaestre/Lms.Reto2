using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using LmsR2.Commerce.Domain.Orders.Repositories;
using LmsR2.Commerce.Domain.Products.Repositories;
using LmsR2.Commerce.Domain.Products.Entities;
using LmsR2.Commerce.Infrastructure.Persistence.InMemory;

namespace LmsR2.Commerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        AddPersistence(services);
        
        return services;
    }
    
    private static void AddPersistence(IServiceCollection services)
    {
        // Stores: Datos compartidos entre requests
        services.AddSingleton<InMemoryOrderStore>();
        services.AddSingleton<InMemoryProductStore>();
        
        // Repositories: Un repo por request
        services.AddScoped<IOrderRepository, InMemoryOrderRepository>();
        services.AddScoped<IProductRepository, InMemoryProductRepository>();
    }
    
    /// <summary>
    /// Carga 5 productos de prueba al iniciar.
    /// </summary>
    public static WebApplication SeedInMemoryData(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var productStore = scope.ServiceProvider.GetRequiredService<InMemoryProductStore>();
            
            if (!productStore.GetAll().Any())
            {
                var products = new[]
                {
                    new Product(Guid.Parse("550e8400-e29b-41d4-a716-446655440000"), "Laptop Gaming", 1299.99m),
                    new Product(Guid.Parse("550e8400-e29b-41d4-a716-446655440001"), "Mouse Inalámbrico", 79.99m),
                    new Product(Guid.Parse("550e8400-e29b-41d4-a716-446655440002"), "Teclado Mecánico", 159.99m),
                    new Product(Guid.Parse("550e8400-e29b-41d4-a716-446655440003"), "Monitor 4K", 449.99m),
                    new Product(Guid.Parse("550e8400-e29b-41d4-a716-446655440004"), "Auriculares Gaming", 199.99m)
                };
                
                foreach (var product in products)
                {
                    productStore.Add(product);
                }
            }
        }
        
        return app;
    }
}