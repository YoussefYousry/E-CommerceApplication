using App.Domain.Models.ECommerce;
using System.Threading;
using System.Threading.Tasks;

namespace App.Application.Interfaces.Repositories.Orders
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(int orderId, CancellationToken cancellationToken = default);
    }
}

