using CustomerRequestManagement.Application.Interfaces;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests
{
    public class GetCustomerRequestsQueryHandler : IRequestHandler<GetCustomerRequestsQuery, List<CustomerRequestDto>>
    {
        private readonly ICustomerRequestRepository _customerRequestRepository;

        public GetCustomerRequestsQueryHandler(ICustomerRequestRepository customerRequestRepository)
        {
            _customerRequestRepository = customerRequestRepository;
        }

        public async Task<List<CustomerRequestDto>> Handle(
            GetCustomerRequestsQuery request,
            CancellationToken cancellationToken)
        {
            return await _customerRequestRepository.GetAllAsync(
                cancellationToken);
        }
    }
}
