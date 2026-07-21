using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Domain.Aggregates.Customer;
using Microsoft.EntityFrameworkCore;

namespace CustomerRequestManagement.Infrastructure.Persistence.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Customer?> GetByPhoneNumberAsync(
            string phoneNumber,
            CancellationToken cancellationToken)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(
                    x => x.PhoneNumber.Value == phoneNumber,
                    cancellationToken);
        }

        public async Task AddAsync(
            Customer customer,
            CancellationToken cancellationToken)
        {
            await _context.Customers.AddAsync(customer, cancellationToken);
        }
    }
}
