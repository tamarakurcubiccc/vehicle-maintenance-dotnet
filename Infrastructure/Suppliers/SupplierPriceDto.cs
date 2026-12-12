using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Suppliers
{
   public record SupplierPriceDto(string Code,decimal Price,bool InStock);
}
