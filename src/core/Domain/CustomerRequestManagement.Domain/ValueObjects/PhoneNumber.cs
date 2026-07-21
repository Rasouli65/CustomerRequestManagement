namespace CustomerRequestManagement.Domain.ValueObjects
{
    public sealed record PhoneNumber
    {
        public string Value { get; private set; } = default!;

        private PhoneNumber()
        {
            // Required by EF Core
        }

        private PhoneNumber(string value)
        {
            Value = value;
        }

        public static PhoneNumber Create(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentException("Phone number is required.", nameof(phoneNumber));

            phoneNumber = phoneNumber.Trim();

            if (phoneNumber.Length < 10 || phoneNumber.Length > 15)
                throw new ArgumentException("Phone number is invalid.", nameof(phoneNumber));

            if (!phoneNumber.All(char.IsDigit))
                throw new ArgumentException("Phone number must contain only digits.", nameof(phoneNumber));

            return new PhoneNumber(phoneNumber);
        }

        public override string ToString() => Value;
    }
}
