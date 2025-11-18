using App.Application.Dtos.Customers;
using App.Application.Services.ECommerce.Customers;
using App.Common.Response;
using Microsoft.AspNetCore.Mvc;

namespace App.Dash.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        /// <summary>
        /// Retrieve all customers.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCustomers(CancellationToken cancellationToken)
        {
            var result = await _customerService.GetCustomersAsync(cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Retrieve a customer by identifier.
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCustomerById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _customerService.GetCustomerByIdAsync(id, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Create a new customer.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            var result = await _customerService.CreateCustomerAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}

