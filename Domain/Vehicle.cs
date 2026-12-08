using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Vehicle
    {
        public string LicensePlate { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ManufactureYear { get; set; }
        public int Mileage { get; set; }

        public List<ServiceRecord> ServiceRecords { get; set; } = [];
    }
}
