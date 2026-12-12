using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ServiceRecords
{
    public record ServiceRecordListItemDto(
       int Id,
       DateTime Date,
       string LicensePlate,
       string MechanicName,
       int Mileage,
       decimal TotalPrice);

    public record ServiceRecordDetailsDto(
      int Id,
      DateTime Date,
      int Mileage,
      string Description,
      string LicensePlate,
      string Vehicle,
      string MechanicName,
      decimal TotalPrice,
      List<ServiceItemDto> Items);

    public record ServiceItemDto(
     string PartCode,
     string PartName,
     int Quantity,
     decimal UnitPrice,
     decimal LineTotal,
     decimal? SupplierPrice,
     bool? InStock);
}
