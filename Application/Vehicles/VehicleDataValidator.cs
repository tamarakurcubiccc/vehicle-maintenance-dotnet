using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Vehicles
{
  
        public class VehicleDataValidator : AbstractValidator<VehicleCommandBase>
        {
            public VehicleDataValidator()
            {
                RuleFor(x => x.LicensePlate)
                    .NotEmpty().WithMessage("License plate is required.")
                    .MaximumLength(10).WithMessage("License plate can have at most 10 characters.");

                RuleFor(x => x.Make).NotEmpty().WithMessage("Make is required.").MaximumLength(50);
                RuleFor(x => x.Model).NotEmpty().WithMessage("Model is required.").MaximumLength(50);

                RuleFor(x => x.ManufactureYear)
                    .InclusiveBetween(1950, DateTime.Now.Year)
                    .WithMessage($"Manufacture year must be between 1950 and {DateTime.Now.Year}.");

                RuleFor(x => x.Mileage).GreaterThanOrEqualTo(0).WithMessage("Mileage cannot be negative.");
            }
        }
}
