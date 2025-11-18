using System.Threading;
using System.Threading.Tasks;
using App.Application.Interfaces.Repositories.Customers;
using App.Domain.Models.ECommerce;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Implementation.Repositories.ECommerce
{
    public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Customers
                .AnyAsync(c => c.Email == email, cancellationToken);
        }
    }
}

