using App.Application.Dtos.Orders;
using App.Common.Response;
using System.Threading;
using System.Threading.Tasks;

namespace App.Application.Services.ECommerce.Orders
{
    public interface IOrderService
    {
        Task<ResponseModel> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken);
        Task<ResponseModel> GetOrderByIdAsync(int id, CancellationToken cancellationToken);
        Task<ResponseModel> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken);
    }
}

