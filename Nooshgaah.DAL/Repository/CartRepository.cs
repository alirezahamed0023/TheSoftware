using Microsoft.EntityFrameworkCore;
using Nooshgaah.BL.IRepositories;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.DAL.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _db;

        public CartRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<CartItem>> GetUserCartAsync(int userId)
            => await _db.CartItems
                        .Include(x => x.Product)
                        .Where(x => x.UserId == userId)
                        .ToListAsync();

        public async Task<CartItem?> GetItemAsync(int userId, int productId)
            => await _db.CartItems
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId && x.ProductId == productId);

        public async Task AddAsync(CartItem item)
            => await _db.CartItems.AddAsync(item);

        public async Task SaveAsync()
            => await _db.SaveChangesAsync();

        public async Task ClearAsync(IEnumerable<CartItem> items)
        {
            _db.CartItems.RemoveRange(items);
            await _db.SaveChangesAsync();
        }
    }

}
