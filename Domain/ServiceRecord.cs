using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class ServiceRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int Mileage { get; set; }
        public string Description { get; set; } = string.Empty;

        public string VehicleLicensePlate { get; set; } = string.Empty;
        public Vehicle? Vehicle { get; set; }

        public int MechanicId { get; set; }
        public Mechanic? Mechanic { get; set; }

        public List<ServiceItem> Items { get; set; } = [];
        public List<Part> Parts { get; set; } = [];
    }
}
