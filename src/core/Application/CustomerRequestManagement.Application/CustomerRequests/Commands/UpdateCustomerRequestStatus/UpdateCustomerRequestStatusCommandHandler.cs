using CustomerRequestManagement.Application.Contracts;
using CustomerRequestManagement.Application.Interfaces;
using CustomerRequestManagement.Domain.Exceptions;
using MediatR;

namespace CustomerRequestManagement.Application.CustomerRequests.Commands.UpdateCustomerRequestStatus
{
    public class UpdateCustomerRequestStatusCommandHandler
    : IRequestHandler<UpdateCustomerRequestStatusCommand>
    {
        private readonly ICustomerRequestRepository _customerRequestRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCustomerRequestStatusCommandHandler(
            ICustomerRequestRepository customerRequestRepository,
            IUnitOfWork unitOfWork)
        {
            _customerRequestRepository = customerRequestRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            UpdateCustomerRequestStatusCommand request,
            CancellationToken cancellationToken)
        {
            var customerRequest =
                await _customerRequestRepository.GetEntityByIdAsync(
                    request.RequestId,
                    cancellationToken);

            if (customerRequest is null)
                throw new DomainException(
                    "Service request not found.");

            customerRequest.ChangeStatus(request.Status);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
