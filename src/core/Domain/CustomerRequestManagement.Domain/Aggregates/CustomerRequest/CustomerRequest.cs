using CustomerRequestManagement.Domain.Common;
using CustomerRequestManagement.Domain.Exceptions;

namespace CustomerRequestManagement.Domain.Aggregates.CustomerRequest
{
    public class CustomerRequest : BaseEntity
    {
        private CustomerRequest()
        {
            // Required by EF Core
        }

        public CustomerRequest(
            Guid customerId,
            RequestType requestType,
            string description)
        {
            CustomerId = customerId;
            RequestType = requestType;
            UpdateDescription(description);

            Status = RequestStatus.New;
            CreatedDate = DateTime.UtcNow;
        }

        public Guid CustomerId { get; private set; }

        public RequestType RequestType { get; private set; }

        public string Description { get; private set; } = default!;

        public DateTime CreatedDate { get; private set; }

        public RequestStatus Status { get; private set; }

        public void UpdateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new DomainException("Description is required.");

            if (description.Length > 1000)
                throw new DomainException("Description cannot exceed 1000 characters.");

            Description = description.Trim();
        }

        public void ChangeStatus(RequestStatus status)
        {
            if (!Enum.IsDefined(typeof(RequestStatus), status))
                throw new DomainException("Invalid request status.");

            Status = status;
        }
    }
}
