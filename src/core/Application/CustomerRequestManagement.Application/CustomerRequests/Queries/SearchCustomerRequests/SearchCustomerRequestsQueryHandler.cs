using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.SearchCustomerRequest
{
    public class SearchCustomerRequestsQueryHandler
        : IRequestHandler<SearchCustomerRequestsQuery, List<CustomerRequestDto>>
    {
        private readonly ICustomerRequestRepository _customerRequestRepository;

        public SearchCustomerRequestsQueryHandler(
            ICustomerRequestRepository customerRequestRepository)
        {
            _customerRequestRepository = customerRequestRepository;
        }

        public async Task<List<CustomerRequestDto>> Handle(
            SearchCustomerRequestsQuery request,
            CancellationToken cancellationToken)
        {
            return await _customerRequestRepository.SearchAsync(
                request.SearchTerm,
                request.Status,
                request.RequestType,
                cancellationToken);
        }
    }
}
