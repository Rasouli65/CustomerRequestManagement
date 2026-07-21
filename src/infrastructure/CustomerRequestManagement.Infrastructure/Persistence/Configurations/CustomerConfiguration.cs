using CustomerRequestManagement.Domain.Aggregates.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustomerRequestManagement.Infrastructure.Persistence.Configurations
{
    public class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
    {
        public void Configure(
            EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);


            builder.ComplexProperty(
                x => x.PhoneNumber,
                phone =>
                {
                    phone.Property(x => x.Value)
                        .HasColumnName("PhoneNumber")
                        .HasMaxLength(15)
                        .IsRequired();
                });
        }
    }
}
