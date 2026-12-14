using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class ApplicationUser:IdentityUser
    {
        public int? MechanicId { get; set; }
        public Mechanic? Mechanic { get; set; }
    }
}
