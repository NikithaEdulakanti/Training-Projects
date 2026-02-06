using FluentValidation;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.Validators
{
    public class AdmissionValidator : AbstractValidator<Admission>
    {
        public AdmissionValidator()
        {
            RuleFor(x => x.BedId).GreaterThan(0).WithMessage("Please select a bed.");
            
            // If Patient is null, we need a PatientId. If Patient is provided, PatientId can be 0 (new patient).
            RuleFor(x => x.PatientId).GreaterThan(0)
                .When(x => x.Patient == null)
                .WithMessage("Patient is required.");

            RuleFor(x => x.PredictedDischargeDate).GreaterThanOrEqualTo(DateTime.UtcNow.Date.AddDays(-1))
                .WithMessage("Predicted discharge date cannot be in the past.");
        }
    }
}
