using CustomerRequestManagement.Domain.Aggregates.CustomerRequest;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CustomerRequestManagement.Infrastructure.Persistence.Configurations
{
    public class CustomerRequestConfiguration
    : IEntityTypeConfiguration<CustomerRequest>
    {
        public void Configure(EntityTypeBuilder<CustomerRequest> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(1000);


            builder.Property(x => x.RequestType)
                .IsRequired()
                .HasConversion<int>();


            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();


            builder.Property(x => x.CreatedDate)
                .IsRequired();


            builder.HasIndex(x => new
            {
                x.CustomerId,
                x.RequestType,
                x.CreatedDate
            });
        }
    }
}
