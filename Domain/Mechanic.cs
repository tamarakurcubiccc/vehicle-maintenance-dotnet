using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Mechanic
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public List<ServiceRecord> ServiceRecords { get; set; } = [];
    }
}
