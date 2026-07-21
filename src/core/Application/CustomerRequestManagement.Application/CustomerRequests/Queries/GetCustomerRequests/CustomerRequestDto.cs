using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;

namespace CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests
{
    public sealed record CustomerRequestDto
    (
        Guid Id,
        string CustomerName,
        string PhoneNumber,
        RequestType RequestType,
        string Description,
        RequestStatus Status,
        DateTime CreatedDate
    );
}
