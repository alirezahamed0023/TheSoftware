using Nooshgaah.BL.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IServices
{
    public interface ICartService
    {
        Task AddItemAsync(int userId, int productId);
        Task<CartViewModel> GetCartAsync(int userId);
    }

}
