using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Vehicles
{
    public static class VehicleMappings
    {
        public static VehicleListItemDto ToDto(this Vehicle vehicle)
        {
            return new VehicleListItemDto(
                vehicle.LicensePlate,
                vehicle.Make,
                vehicle.Model,
                vehicle.ManufactureYear);
        }

        public static Vehicle ToVehicle(this Commands.CreateVehicleCommand command)
        {
            return new Vehicle
            {
                LicensePlate = command.LicensePlate,
                Make = command.Make,
                Model = command.Model,
                ManufactureYear = command.ManufactureYear,
                Mileage = command.Mileage
            };
        }
    }
}
