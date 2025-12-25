using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
    }
}
