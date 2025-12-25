using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IServices
{
    public interface ISmsService
    {
        void Send(string phone, string message);
    }
}
