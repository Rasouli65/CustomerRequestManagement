using CustomerRequestManagement.Application.Contracts;
using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Domain.Aggregates.Customer;
using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using CustomerRequestManagement.Domain.ValueObjects;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Commands.CreateCustomerRequest
{
    public class CreateCustomerRequestCommandHandler
        : IRequestHandler<CreateCustomerRequestCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ICustomerRequestRepository _customerRequestRepository;
        private readonly IUnitOfWork _unitOfWork;


        public CreateCustomerRequestCommandHandler(
            ICustomerRepository customerRepository,
            ICustomerRequestRepository customerRequestRepository,
            IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _customerRequestRepository = customerRequestRepository;
            _unitOfWork = unitOfWork;
        }


        public async Task<Guid> Handle(
            CreateCustomerRequestCommand request,
            CancellationToken cancellationToken)
        {
            var phoneNumber =
                PhoneNumber.Create(request.PhoneNumber);


            var customer =
                await _customerRepository.GetByPhoneNumberAsync(
                    phoneNumber.Value,
                    cancellationToken);


            if (customer is null)
            {
                customer = new Customer(
                    request.CustomerName,
                    phoneNumber);


                await _customerRepository.AddAsync(
                    customer,
                    cancellationToken);
            }


            var customerRequest =
                new CustomerRequest(
                    customer.Id,
                    request.RequestType,
                    request.Description);


            await _customerRequestRepository.AddAsync(
                customerRequest,
                cancellationToken);


            await _unitOfWork.SaveChangesAsync(
                cancellationToken);


            return customerRequest.Id;
        }
    }
}