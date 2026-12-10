using Application.Parts.Commands;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Parts
{
    public static class PartMappings
    {
        public static PartDto ToDto(this Part part)
        {
            return new PartDto(part.Code, part.Name, part.Price);
        }
        public static Part ToPart(this CreatePartCommand command)
        {
            return new Part
            {
                Code = command.Code,
                Name = command.Name,
                Price = command.Price
            };
        }
    }
}
