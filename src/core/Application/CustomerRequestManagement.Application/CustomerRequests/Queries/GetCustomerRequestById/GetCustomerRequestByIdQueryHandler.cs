using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequestById
{
    public class GetCustomerRequestByIdQueryHandler
    : IRequestHandler<GetCustomerRequestByIdQuery, CustomerRequestDto?>
    {
        private readonly ICustomerRequestRepository _repository;

        public GetCustomerRequestByIdQueryHandler(
            ICustomerRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<CustomerRequestDto?> Handle(
            GetCustomerRequestByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetByIdAsync(
                request.Id,
                cancellationToken);
        }
    }
}
