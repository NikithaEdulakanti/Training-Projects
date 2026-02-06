using FluentValidation;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.Validators
{
    public class BedValidator : AbstractValidator<Bed>
    {
        public BedValidator()
        {
            RuleFor(x => x.BedNumber).NotEmpty().WithMessage("Bed Number is required.");
            RuleFor(x => x.RoomNumber).NotEmpty().WithMessage("Room Number is required.");
            RuleFor(x => x.Ward).IsInEnum();
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}
