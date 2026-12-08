using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Vehicles
{
    public record VehicleListItemDto(string LicensePlate, string Make, string Model, int ManufactureYear);

    public record VehicleDetailsDto(string LicensePlate,
        string Make,
        string Model,
        int ManufactureYear,
        int Mileage,
        int ServiceCount,
        DateTime? LastServiceDate);
}
