using CustomerRequestManagement.Application.Contracts;
using CustomerRequestManagement.Domain.Aggregates.Customer;
using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using Microsoft.EntityFrameworkCore;

namespace CustomerRequestManagement.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IUnitOfWork
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<CustomerRequest> CustomerRequests => Set<CustomerRequest>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
