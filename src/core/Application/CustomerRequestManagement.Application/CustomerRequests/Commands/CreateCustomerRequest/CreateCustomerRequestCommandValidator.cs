using FluentValidation;

namespace CustomerRequestManagement.Application.CustomerRequests.Commands.CreateCustomerRequest
{
    public class CreateCustomerRequestCommandValidator
        : AbstractValidator<CreateCustomerRequestCommand>
    {
        public CreateCustomerRequestCommandValidator()
        {
            RuleFor(x => x.CustomerName)
                .NotEmpty()
                .WithMessage("Customer name is required.")
                .MaximumLength(100)
                .WithMessage("Customer name cannot exceed 100 characters.");


            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .MaximumLength(15)
                .WithMessage("Phone number cannot exceed 15 characters.");


            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Request description is required.")
                .MaximumLength(500)
                .WithMessage("Request description cannot exceed 500 characters.");


            RuleFor(x => x.RequestType)
                .IsInEnum()
                .WithMessage("Invalid request type.");
        }
    }
}