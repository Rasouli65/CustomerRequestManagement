using CustomerRequestManagement.Domain.Common;
using CustomerRequestManagement.Domain.Exceptions;
using CustomerRequestManagement.Domain.ValueObjects;

namespace CustomerRequestManagement.Domain.Aggregates.Customer
{
    public class Customer : BaseEntity
    {
        private Customer()
        {
            // Required by EF Core
        }

        public Customer(string name, PhoneNumber phoneNumber)
        {
            UpdateName(name);
            ChangePhoneNumber(phoneNumber);
        }

        public string Name { get; private set; } = default!;

        public PhoneNumber PhoneNumber { get; private set; } = default!;


        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Customer name is required.");

            Name = name.Trim();
        }


        public void ChangePhoneNumber(PhoneNumber phoneNumber)
        {
            ArgumentNullException.ThrowIfNull(phoneNumber);

            PhoneNumber = phoneNumber;
        }
    }
}