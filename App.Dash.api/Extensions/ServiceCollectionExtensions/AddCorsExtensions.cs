namespace App.Api.Extensions.ServiceCollectionExtensions;

public static class AddCorsExtensions
{
    public static IServiceCollection AddAppCors(this IServiceCollection services, IConfiguration config)
    {
        var origins = (config["Cors_Origins"] ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        services.AddCors(o => o.AddPolicy("_myAllowSpecificOrigins",
            p => p.WithOrigins(origins.Length == 0 ? new[] { "http://localhost", "https://localhost" } : origins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()));
        return services;
    }
}
