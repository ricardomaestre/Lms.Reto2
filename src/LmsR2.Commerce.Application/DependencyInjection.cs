using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace LmsR2.Commerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registrar todos los handlers automáticamente
        RegisterHandlers(services);
        
        return services;
    }
    
    private static void RegisterHandlers(IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        // Buscar todas las clases que terminan en "Handler"
        var handlerTypes = assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Handler", StringComparison.Ordinal) && 
                          type.IsClass && 
                          !type.IsAbstract &&
                          type.IsPublic &&
                          type.GetConstructors().Any(c => c.IsPublic))
            .ToArray();
        
        // Registrar cada handler
        foreach (var handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);
        }
    }
}
