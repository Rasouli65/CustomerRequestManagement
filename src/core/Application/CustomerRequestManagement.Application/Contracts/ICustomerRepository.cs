using CustomerRequestManagement.Domain.Aggregates.Customer;

namespace CustomerRequestManagement.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByPhoneNumberAsync(
            string phoneNumber,
            CancellationToken cancellationToken);

        Task<Customer?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken);
    }
}
