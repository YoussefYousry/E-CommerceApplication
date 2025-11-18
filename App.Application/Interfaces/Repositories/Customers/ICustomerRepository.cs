using System.Threading;
using System.Threading.Tasks;
using App.Domain.Models.ECommerce;

namespace App.Application.Interfaces.Repositories.Customers
{
    public interface ICustomerRepository : IBaseRepository<Customer>
    {
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    }
}

