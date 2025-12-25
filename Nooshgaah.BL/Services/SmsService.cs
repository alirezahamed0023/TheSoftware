using Nooshgaah.BL.IServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.Services
{
    public class SmsService : ISmsService
    {
        public void Send(string phone, string message)
        {
            Console.WriteLine($"SMS to {phone}: {message}");
        }

    }
}
