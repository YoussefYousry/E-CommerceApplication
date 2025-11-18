using App.Application.Dtos.Products;
using App.Application.Services.ECommerce.Products;
using App.Common.Response;
using Microsoft.AspNetCore.Mvc;

namespace App.Dash.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Retrieve all products.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProducts(CancellationToken cancellationToken)
        {
            var result = await _productService.GetProductsAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Create a new product.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
        {
            var result = await _productService.CreateProductAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}

