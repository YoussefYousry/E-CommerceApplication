using System;
using System.Threading;
using System.Threading.Tasks;
using App.Domain.Models.ECommerce;

namespace App.Application.Interfaces.Repositories.Orders
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(Guid orderId, CancellationToken cancellationToken = default);
    }
}

