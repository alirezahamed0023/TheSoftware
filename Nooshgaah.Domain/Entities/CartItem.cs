using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.Domain.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public Product Product { get; set; }

    }
}
