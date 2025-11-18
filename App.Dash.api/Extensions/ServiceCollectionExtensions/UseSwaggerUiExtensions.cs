namespace App.Api.Extensions.ServiceCollectionExtensions;

public static class UseSwaggerUiExtensions
{
    public static void UseAppSwaggerUI(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Assessment APIs v1");
        });
    }
}
