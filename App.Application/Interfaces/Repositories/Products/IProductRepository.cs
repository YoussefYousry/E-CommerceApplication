using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using App.Domain.Models.ECommerce;

namespace App.Application.Interfaces.Repositories.Products
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Task<IReadOnlyCollection<Product>> GetByIdsAsync(IEnumerable<Guid> productIds, CancellationToken cancellationToken = default);
    }
}

