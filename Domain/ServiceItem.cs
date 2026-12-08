using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class ServiceItem
    {
        public int ServiceRecordId { get; set; }
        public ServiceRecord? ServiceRecord { get; set; }

        public string PartCode { get; set; } = string.Empty;
        public Part? Part { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
