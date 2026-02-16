using LmsR2.Commerce.Application;
using LmsR2.Commerce.Infrastructure;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
ConfigureServices(builder.Services);

var app = builder.Build();

// Configure the HTTP request pipeline.
ConfigurePipeline(app);

// Cargar datos de prueba automáticamente
app.SeedInMemoryData();

app.Run();

static void ConfigureServices(IServiceCollection services)
{
    // ASP.NET Core services
    services.AddControllers();
    services.AddEndpointsApiExplorer();
    
    // API Documentation
    services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo 
        { 
            Title = "LmsR2 Commerce API", 
            Version = "v1",
            Description = "API para el sistema de comercio - Reto 2 Arquitectura",
            Contact = new OpenApiContact { Name = "Reto 2 - Arquitectura" }
        });
    });
    
    // Capas de la aplicación
    services.AddApplication();
    services.AddInfrastructure();
    
    // Monitoreo de estado
    services.AddHealthChecks()
        .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());
 
}

static void ConfigurePipeline(WebApplication app)
{
    // Development environment
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "LmsR2 Commerce API v1");
            c.RoutePrefix = "swagger"; // Swagger UI accesible en /swagger
        });
    }

    // Security headers - HTTPS redirection disabled for development
    app.UseAuthorization();
    
    // API endpoints
    app.MapControllers();
    
    // Health check endpoint
    app.MapHealthChecks("/health");
 
}
