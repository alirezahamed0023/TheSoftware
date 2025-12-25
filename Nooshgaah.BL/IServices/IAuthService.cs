using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IServices
{
    public interface IAuthService
    {
        Task SendOtpAsync(string phone, string name);
        Task<int> VerifyOtpAsync(string phone, string code, string name);
    }

}
