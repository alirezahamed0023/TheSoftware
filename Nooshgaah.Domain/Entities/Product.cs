using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.Domain.Entities
{
    public class Product
    {
        public Product(string Title, long Price)
        {
            this.Title = Title;
            this.Price = Price;
        }
        public int Id { get; set; }
        public string Title { get; set; }
        public long Price { get; set; }
        public string ImageUrl { get; set; } = "";
    }
}
