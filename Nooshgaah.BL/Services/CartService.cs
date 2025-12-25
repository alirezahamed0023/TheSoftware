using Nooshgaah.BL.IRepositories;
using Nooshgaah.BL.IServices;
using Nooshgaah.BL.ViewModels;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cart;

        public CartService(ICartRepository cart)
        {
            _cart = cart;
        }

        public async Task AddItemAsync(int userId, int productId)
        {
            var item = await _cart.GetItemAsync(userId, productId);

            if (item == null)
            {
                await _cart.AddAsync(new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            await _cart.SaveAsync();
        }

        public async Task<CartViewModel> GetCartAsync(int userId)
        {
            var cartItems = await _cart.GetUserCartAsync(userId);
            var cartItemsViewModel = cartItems
                                        .Select(i => (CartItemViewModel)i)
                                        .ToList();

            return new CartViewModel
            {
                Items = cartItemsViewModel
            };
        }
    }

}
