using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using App.Application.Dtos.Orders;
using App.Common.Response;
using App.Domain.Consts;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace App.Application.Services.ECommerce.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseModel _responseModel;
        private readonly IStringLocalizer _localizer;

        public OrderService(
            IUnitOfWork unitOfWork,
            IResponseModel responseModel,
            IStringLocalizer localizer)
        {
            _unitOfWork = unitOfWork;
            _responseModel = responseModel;
            _localizer = localizer;
        }

        public async Task<ResponseModel> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken: cancellationToken);
            if (customer == null)
            {
                return _responseModel.Response(StatusCodes.Status404NotFound, true, _localizer["CustomerNotFound"], null);
            }

            var requestedProductIds = request.Products.Select(p => p.ProductId).Distinct().ToList();
            var products = await _unitOfWork.Products.GetByIdsAsync(requestedProductIds, cancellationToken);
            if (products.Count != requestedProductIds.Count)
            {
                return _responseModel.Response(StatusCodes.Status400BadRequest, true, _localizer["OrderProductMissing"], null);
            }

            var productDictionary = products.ToDictionary(p => p.Id);
            var order = new Domain.Models.ECommerce.Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            double totalPrice = 0;
            foreach (var product in request.Products)
            {
                var productEntity = productDictionary[product.ProductId];
                order.OrderProducts.Add(new Domain.Models.ECommerce.OrderProduct
                {
                    ProductId = productEntity.Id,
                    Quantity = product.Quantity,
                    UnitPrice = productEntity.Price
                });

                totalPrice += productEntity.Price * product.Quantity;
            }

            order.TotalPrice = Math.Round(totalPrice, 2);

            await _unitOfWork.Orders.AddAsync(order, "System", cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var responseData = MapOrder(order, customer.Name);
            return _responseModel.Response(StatusCodes.Status201Created, false, _localizer["OrderCreated"], responseData);
        }

        public async Task<ResponseModel> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(id, cancellationToken);
            if (order == null)
            {
                return _responseModel.Response(StatusCodes.Status404NotFound, true, _localizer["OrderNotFound"], null);
            }

            var data = MapOrder(order, order.Customer?.Name ?? string.Empty);
            return _responseModel.Response(StatusCodes.Status200OK, false, _localizer["OrderFetched"], data);
        }

        public async Task<ResponseModel> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(id, cancellationToken);
            if (order == null)
            {
                return _responseModel.Response(StatusCodes.Status404NotFound, true, _localizer["OrderNotFound"], null);
            }

            if (order.Status == request.Status)
            {
                return _responseModel.Response(StatusCodes.Status200OK, false, _localizer["OrderStatusNoChange"], null);
            }

            if (request.Status == OrderStatus.Delivered && order.Status != OrderStatus.Delivered)
            {
                foreach (var orderProduct in order.OrderProducts)
                {
                    if (orderProduct.Product == null)
                    {
                        continue;
                    }

                    if (orderProduct.Product.Stock < orderProduct.Quantity)
                    {
                        return _responseModel.Response(StatusCodes.Status400BadRequest, true, _localizer["ProductStockInsufficient"], null);
                    }

                    orderProduct.Product.Stock -= orderProduct.Quantity;
                    _unitOfWork.Products.Update(orderProduct.Product, "System");
                }
            }

            order.Status = request.Status;
            _unitOfWork.Orders.Update(order, "System");
            await _unitOfWork.SaveChangesAsync();

            return _responseModel.Response(StatusCodes.Status200OK, false, _localizer["OrderStatusUpdated"], null);
        }

        private static OrderDetailsResponse MapOrder(Domain.Models.ECommerce.Order order, string customerName) => new()
        {
            Id = order.Id,
            CustomerName = customerName,
            Status = order.Status,
            ProductsCount = order.OrderProducts.Sum(op => op.Quantity),
            OrderDate = order.OrderDate,
            TotalPrice = order.TotalPrice
        };
    }
}

