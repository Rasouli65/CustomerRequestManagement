using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests
{
    public record GetCustomerRequestsQuery()
        : IRequest<List<CustomerRequestDto>>;
}
