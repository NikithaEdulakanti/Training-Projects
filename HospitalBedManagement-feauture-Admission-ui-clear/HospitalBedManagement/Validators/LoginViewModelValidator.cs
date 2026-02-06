using FluentValidation;
using HospitalBedManagement.ViewModels;

namespace HospitalBedManagement.Validators
{
    public class LoginViewModelValidator : AbstractValidator<LoginViewModel>
    {
        public LoginViewModelValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required")
                .Matches(@"^\d{5}$").WithMessage("User ID must be exactly a 5-digit number");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(5).WithMessage("Password must be at least 5 characters")
                .MaximumLength(10).WithMessage("Password must not exceed 10 characters")
                .Matches(@"[\W_]").WithMessage("Password must contain at least one special character");
        }
    }
}
