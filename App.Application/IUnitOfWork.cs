using System;
using System.Threading.Tasks;
using App.Application.Interfaces.Repositories.Customers;
using App.Application.Interfaces.Repositories.Orders;
using App.Application.Interfaces.Repositories.Products;
using Microsoft.EntityFrameworkCore.Storage;

namespace App.Application
{
    public interface IUnitOfWork : IDisposable
    {
        ICustomerRepository Customers { get; }
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }

        int SaveChanges();
        Task<int> SaveChangesAsync();

        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();

    }
}