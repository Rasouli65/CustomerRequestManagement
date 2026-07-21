using CustomerRequestManagement.Application.Contracts;
using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Infrastructure.Persistence;
using CustomerRequestManagement.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace CustomerRequestManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(
                options =>
                options.UseSqlServer(
                    configuration.GetConnectionString(
                        "DefaultConnection")));


            services.AddScoped<IUnitOfWork>(
                sp => sp.GetRequiredService<ApplicationDbContext>());


            services.AddScoped<ICustomerRepository, CustomerRepository>();

            services.AddScoped<ICustomerRequestRepository, CustomerRequestRepository>();


            return services;
        }
    }
}
