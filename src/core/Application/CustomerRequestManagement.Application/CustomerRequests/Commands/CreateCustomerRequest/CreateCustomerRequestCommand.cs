using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Commands.CreateCustomerRequest
{
    public record CreateCustomerRequestCommand(
        string CustomerName,
        string PhoneNumber,
        RequestType RequestType,
        string Description
    ) : IRequest<Guid>;
}