using System;
using System.Threading;
using System.Threading.Tasks;
using App.Application.Dtos.Customers;
using App.Common.Response;

namespace App.Application.Services.ECommerce.Customers
{
    public interface ICustomerService
    {
        Task<ResponseModel> GetCustomersAsync(CancellationToken cancellationToken);
        Task<ResponseModel> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<ResponseModel> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    }
}

