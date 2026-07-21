using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Commands.UpdateCustomerRequestStatus
{
    public record UpdateCustomerRequestStatusCommand(
        Guid RequestId,
        RequestStatus Status
    ) : IRequest;
}
