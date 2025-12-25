using Microsoft.EntityFrameworkCore;
using Nooshgaah.BL.IRepositories;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.DAL.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<User?> GetByPhoneAsync(string phone)
        {
            return await _db.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }
    }
}
