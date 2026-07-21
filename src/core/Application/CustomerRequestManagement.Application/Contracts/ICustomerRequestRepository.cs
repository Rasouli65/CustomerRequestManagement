using CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests;
using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;

namespace CustomerRequestManagement.Application.Interfaces
{
    public interface ICustomerRequestRepository
    {
        Task AddAsync(
            CustomerRequest customerRequest,
            CancellationToken cancellationToken);

        Task<CustomerRequest?> GetEntityByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task<CustomerRequestDto?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task<List<CustomerRequestDto>> GetAllAsync(
        CancellationToken cancellationToken);

        Task<List<CustomerRequestDto>> SearchAsync(
            string? searchTerm,
            RequestStatus? status,
            RequestType? requestType,
            CancellationToken cancellationToken);
    }
}
