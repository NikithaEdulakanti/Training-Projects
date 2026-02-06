using FluentValidation;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.Validators
{
    public class PatientValidator : AbstractValidator<Patient>
    {
        public PatientValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Patient name is required.")
                .Matches(@"^[a-zA-Z\s\-\.]+$").WithMessage("Patient name cannot contain numbers or special characters.");
            
            RuleFor(x => x.Age).InclusiveBetween(0, 150).WithMessage("Age must be between 0 and 150.");
            RuleFor(x => x.ContactNumber).NotEmpty().Matches(@"^\d{10}$").WithMessage("Contact number must be 10 digits.");
            RuleFor(x => x.Gender).NotEmpty();
        }
    }
}
