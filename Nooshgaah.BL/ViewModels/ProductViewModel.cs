using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public long Price { get; set; }
        public string ImageUrl { get; set; } = "";

        public static implicit operator ProductViewModel(Product model)
        {
            return new ProductViewModel
            {
                Id = model.Id,
                Title = model.Title,
                Price = model.Price,
                ImageUrl = model.ImageUrl
            };
        }
    }
}
