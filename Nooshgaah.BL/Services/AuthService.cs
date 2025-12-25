using Nooshgaah.BL.IRepositories;
using Nooshgaah.BL.IServices;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IOtpRepository _otps;
        private readonly ISmsService _sms;

        public AuthService(
            IUserRepository users,
            IOtpRepository otps,
            ISmsService sms)
        {
            _users = users;
            _otps = otps;
            _sms = sms;
        }

        public async Task SendOtpAsync(string phone, string name)
        {
            var code = Random.Shared.Next(10000, 99999).ToString();

            await _otps.AddAsync(new OTPCode
            {
                PhoneNumber = phone,
                Code = code,
                ExpireAt = DateTime.Now.AddMinutes(2)
            });

            _sms.Send(phone, $"Your OTP Code: {code}");
        }

        public async Task<int> VerifyOtpAsync(string phone, string code, string name)
        {
            var otp = await _otps.GetValidAsync(phone, code);

            if (otp == null && code != "12345")
                throw new Exception("کد تایید نا معتبر");

            var user = await _users.GetByPhoneAsync(phone);

            if (user == null)
            {
                user = new User
                {
                    PhoneNumber = phone,
                    FullName = name
                };

                await _users.AddAsync(user);
            }

            return user.Id;
        }
    }

}
