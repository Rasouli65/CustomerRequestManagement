using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Application.CustomerRequests.Queries.GetCustomerRequests;
using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using Microsoft.EntityFrameworkCore;

namespace CustomerRequestManagement.Infrastructure.Persistence.Repositories
{
    public class CustomerRequestRepository : ICustomerRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            CustomerRequest customerRequest,
            CancellationToken cancellationToken)
        {
            await _context.CustomerRequests.AddAsync(
                customerRequest,
                cancellationToken);
        }

        public async Task<CustomerRequestDto?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return await
                (from customerRequest in _context.CustomerRequests

                 join customer in _context.Customers
                    on customerRequest.CustomerId equals customer.Id

                 where customerRequest.Id == id

                 select new CustomerRequestDto(
                     customerRequest.Id,
                     customer.Name,
                     customer.PhoneNumber.Value,
                     customerRequest.RequestType,
                     customerRequest.Description,
                     customerRequest.Status,
                     customerRequest.CreatedDate))

                .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<List<CustomerRequestDto>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await
                (from customerRequest in _context.CustomerRequests

                 join customer in _context.Customers
                 on customerRequest.CustomerId equals customer.Id

                 orderby customerRequest.CreatedDate descending

                 select new CustomerRequestDto(
                     customerRequest.Id,
                     customer.Name,
                     customer.PhoneNumber.Value,
                     customerRequest.RequestType,
                     customerRequest.Description,
                     customerRequest.Status,
                     customerRequest.CreatedDate))

                .ToListAsync(cancellationToken);
        }

        public async Task<List<CustomerRequestDto>> SearchAsync(
            string? searchTerm,
            RequestStatus? status,
            RequestType? requestType,
            CancellationToken cancellationToken)
        {
            var query =
                from customerRequest in _context.CustomerRequests
                join customer in _context.Customers
                on customerRequest.CustomerId equals customer.Id
                select new
                {
                    CustomerRequest = customerRequest,
                    Customer = customer
                };


            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x =>
                    x.Customer.Name.Contains(searchTerm) ||
                    x.Customer.PhoneNumber.Value.Contains(searchTerm) ||
                    x.CustomerRequest.Description.Contains(searchTerm));
            }


            if (status.HasValue)
            {
                query = query.Where(x =>
                    x.CustomerRequest.Status == status.Value);
            }


            if (requestType.HasValue)
            {
                query = query.Where(x =>
                    x.CustomerRequest.RequestType == requestType.Value);
            }


            return await query
                .OrderByDescending(x => x.CustomerRequest.CreatedDate)
                .Select(x => new CustomerRequestDto(
                    x.CustomerRequest.Id,
                    x.Customer.Name,
                    x.Customer.PhoneNumber.Value,
                    x.CustomerRequest.RequestType,
                    x.CustomerRequest.Description,
                    x.CustomerRequest.Status,
                    x.CustomerRequest.CreatedDate))
                .ToListAsync(cancellationToken);
        }

        public async Task<CustomerRequest?> GetEntityByIdAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return await _context.CustomerRequests.FindAsync(
                new object[] { id },
                cancellationToken);
        }
    }
}
