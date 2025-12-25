using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.ViewModels
{
    public class CartItemViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }

        public string Title { get; set; }
        public string ImageUrl { get; set; }

        public long Price { get; set; }
        public int Quantity { get; set; }

        public long Total => Price * Quantity;

        public static implicit operator CartItemViewModel(CartItem model)
        {
            return new CartItemViewModel
            {
              Id = model.Id,
              ImageUrl = model.Product.ImageUrl,
              Price = model.Product.Price,
              ProductId = model.ProductId,
              Quantity = model.Quantity,
              Title = model.Product.Title
            };
        }
    }

}
