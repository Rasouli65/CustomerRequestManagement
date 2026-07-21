using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests
{
    public record GetCustomerRequestByIdQuery(Guid Id) : IRequest<CustomerRequestDto>;
}
