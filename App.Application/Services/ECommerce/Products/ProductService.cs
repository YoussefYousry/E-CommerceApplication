using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using App.Application.Dtos.Products;
using App.Common.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace App.Application.Services.ECommerce.Products
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseModel _responseModel;
        private readonly IStringLocalizer _localizer;

        public ProductService(
            IUnitOfWork unitOfWork,
            IResponseModel responseModel,
            IStringLocalizer localizer)
        {
            _unitOfWork = unitOfWork;
            _responseModel = responseModel;
            _localizer = localizer;
        }

        public async Task<ResponseModel> GetProductsAsync(CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.Products.GetAllAsync(withNoTracking: true, cancellationToken: cancellationToken);
            var data = products.Select(ToResponse).ToList();
            return _responseModel.Response(StatusCodes.Status200OK, false, _localizer["ProductsFetched"], data);
        }

        public async Task<ResponseModel> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
        {
            var product = new Domain.Models.ECommerce.Product
            {
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Price = Math.Round(request.Price, 2),
                Stock = request.Stock
            };

            await _unitOfWork.Products.AddAsync(product, "System", cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var data = ToResponse(product);
            return _responseModel.Response(StatusCodes.Status201Created, false, _localizer["ProductCreated"], data);
        }

        private static ProductResponse ToResponse(Domain.Models.ECommerce.Product product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock
        };
    }
}

