using FluentValidation;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.Validators
{
    public class PatientValidator : AbstractValidator<Patient>
    {
        public PatientValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Patient name is required.");
            
            RuleFor(x => x.Age).InclusiveBetween(0, 150).WithMessage("Age must be between 0 and 150.");
            RuleFor(x => x.Gender).NotEmpty();
        }
    }
}
