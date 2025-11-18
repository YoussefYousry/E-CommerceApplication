using App.Application.Interfaces.Repositories.Products;
using App.Domain.Models.ECommerce;

namespace App.Infrastructure.Seeds.Products
{
    public static class ProductSeeds
    {
        private static readonly Product[] DefaultProducts =
        {
            new()
            {
                Name = "Wireless Headphones",
                Description = "Noise cancelling over-ear headphones with 30h battery life",
                Price = 199.99,
                Stock = 50
            },
            new()
            {
                Name = "Gaming Mouse",
                Description = "Ergonomic RGB gaming mouse with 8 programmable buttons",
                Price = 79.99,
                Stock = 120
            },
            new()
            {
                Name = "4K Monitor",
                Description = "27-inch 4K UHD monitor with HDR support",
                Price = 349.00,
                Stock = 20
            }
        };

        public static async Task SeedAsync(IProductRepository productRepository, string createdBy, CancellationToken cancellationToken = default)
        {
            var existingProducts = await productRepository.CountAsync(cancellationToken);
            if (existingProducts > 0)
            {
                return;
            }

            await productRepository.AddRangeAsync(DefaultProducts, createdBy, cancellationToken);
        }
    }
}

