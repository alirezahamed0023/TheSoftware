using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IRepositories
{
    public interface IUserRepository
    {
        Task<User?> GetByPhoneAsync(string phone);
        Task AddAsync(User user);
    }

}
