using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IRepositories
{
    public interface IOtpRepository
    {
        Task AddAsync(OTPCode code);
        Task<OTPCode?> GetValidAsync(string phone, string code);
    }

}
