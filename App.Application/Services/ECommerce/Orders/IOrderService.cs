using System;
using System.Threading;
using System.Threading.Tasks;
using App.Application.Dtos.Orders;
using App.Common.Response;

namespace App.Application.Services.ECommerce.Orders
{
    public interface IOrderService
    {
        Task<ResponseModel> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken);
        Task<ResponseModel> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<ResponseModel> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken);
    }
}

