using System.Threading;
using System.Threading.Tasks;
using App.Application.Dtos.Products;
using App.Common.Response;

namespace App.Application.Services.ECommerce.Products
{
    public interface IProductService
    {
        Task<ResponseModel> GetProductsAsync(CancellationToken cancellationToken);
        Task<ResponseModel> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);
    }
}

