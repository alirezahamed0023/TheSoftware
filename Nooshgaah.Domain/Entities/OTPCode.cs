using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.Domain.Entities
{
    public class OTPCode
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = "";
        public string Code { get; set; } = "";
        public DateTime ExpireAt { get; set; }
    }
}
