using App.Application.Services.ECommerce.Customers;
using App.Application.Services.ECommerce.Orders;
using App.Application.Services.ECommerce.Products;
using App.Infrastructure.Seeds.Products;

namespace App.Api.Extensions.ServiceCollectionExtensions;

public static class AddAppServicesExtensions
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddTransient<IResponseModel, ResponseModel>();

        return services;
    }

    public static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

        await ProductSeeds.SeedAsync(productRepository, "Seeder", CancellationToken.None);
        await unitOfWork.SaveChangesAsync();
    }
}
