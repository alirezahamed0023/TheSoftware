using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IRepositories
{
    public interface ICartRepository
    {
        Task<List<CartItem>> GetUserCartAsync(int userId);
        Task ClearAsync(IEnumerable<CartItem> items);
        Task<CartItem?> GetItemAsync(int userId, int productId);
        Task AddAsync(CartItem item);
        Task SaveAsync();
    }

}
