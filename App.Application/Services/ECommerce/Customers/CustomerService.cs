using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using App.Application.Dtos.Customers;
using App.Common.Response;
using App.Domain.Models.ECommerce;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace App.Application.Services.ECommerce.Customers
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IResponseModel _responseModel;
        private readonly IStringLocalizer _localizer;

        public CustomerService(
            IUnitOfWork unitOfWork,
            IResponseModel responseModel,
            IStringLocalizer localizer)
        {
            _unitOfWork = unitOfWork;
            _responseModel = responseModel;
            _localizer = localizer;
        }

        public async Task<ResponseModel> GetCustomersAsync(CancellationToken cancellationToken)
        {
            var customers = await _unitOfWork.Customers.GetAllAsync(withNoTracking: true, cancellationToken: cancellationToken);
            var result = customers.Select(ToResponse).ToList();
            return _responseModel.Response(StatusCodes.Status200OK, false, _localizer["CustomersFetched"], result);
        }

        public async Task<ResponseModel> GetCustomerByIdAsync(int id, CancellationToken cancellationToken)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken: cancellationToken);
            if (customer == null)
            {
                return _responseModel.Response(StatusCodes.Status404NotFound, true, _localizer["CustomerNotFound"], null);
            }

            return _responseModel.Response(StatusCodes.Status200OK, false, _localizer["CustomerFetched"], ToResponse(customer));
        }

        public async Task<ResponseModel> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            var emailExists = await _unitOfWork.Customers.EmailExistsAsync(request.Email, cancellationToken);
            if (emailExists)
            {
                return _responseModel.Response(StatusCodes.Status409Conflict, true, _localizer["CustomerEmailExists"], null);
            }

            var customer = new Domain.Models.ECommerce.Customer
            {
                Name = request.Name.Trim(),
                Email = request.Email.Trim(),
                Phone = request.Phone?.Trim()
            };

            await _unitOfWork.Customers.AddAsync(customer, "System", cancellationToken);
            await _unitOfWork.SaveChangesAsync();

            var data = ToResponse(customer);
            return _responseModel.Response(StatusCodes.Status201Created, false, _localizer["CustomerCreated"], data);
        }

        private static CustomerResponse ToResponse(Customer customer) => new()
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone
        };
    }
}

