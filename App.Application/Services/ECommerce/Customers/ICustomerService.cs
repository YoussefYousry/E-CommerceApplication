using App.Application.Dtos.Customers;
using App.Common.Response;
using System.Threading;
using System.Threading.Tasks;

namespace App.Application.Services.ECommerce.Customers
{
    public interface ICustomerService
    {
        Task<ResponseModel> GetCustomersAsync(CancellationToken cancellationToken);
        Task<ResponseModel> GetCustomerByIdAsync(int id, CancellationToken cancellationToken);
        Task<ResponseModel> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    }
}

