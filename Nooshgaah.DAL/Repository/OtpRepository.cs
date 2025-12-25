using Microsoft.EntityFrameworkCore;
using Nooshgaah.Domain.Entities;
using Nooshgaah.BL.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.DAL.Repository
{
    public class OtpRepository : IOtpRepository
    {
        private readonly AppDbContext _db;

        public OtpRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(OTPCode code)
        {
            _db.OTPs.Add(code);
            await _db.SaveChangesAsync();
        }

        public async Task<OTPCode?> GetValidAsync(string phone, string code)
            => await _db.OTPs.FirstOrDefaultAsync(x =>
                x.PhoneNumber == phone &&
                x.Code == code &&
                x.ExpireAt > DateTime.Now);
    }

}
