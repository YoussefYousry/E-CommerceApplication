using System;
using System.Threading;
using System.Threading.Tasks;
using App.Application.Interfaces.Repositories.Orders;
using App.Domain.Models.ECommerce;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Implementation.Repositories.ECommerce
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .AsTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        }
    }
}

