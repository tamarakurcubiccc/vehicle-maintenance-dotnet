using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ServiceRecords
{
    public static class ServiceItemMappings
    {
        public static ServiceItemDto ToDto(this ServiceItem item)
        {
            return new ServiceItemDto(
                item.PartCode,
                item.Part?.Name ?? string.Empty,
                item.Quantity,
                item.UnitPrice,
                item.Quantity * item.UnitPrice,
                null,
                null);
        }
    }

}
