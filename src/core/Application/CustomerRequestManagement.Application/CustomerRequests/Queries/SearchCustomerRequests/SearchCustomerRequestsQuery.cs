using CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests;
using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.SearchCustomerRequest
{

    public record SearchCustomerRequestsQuery(
        string? SearchTerm,
        RequestStatus? Status,
        RequestType? RequestType
    ) : IRequest<List<CustomerRequestDto>>;
}
