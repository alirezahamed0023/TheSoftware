using Nooshgaah.BL.IRepositories;
using Nooshgaah.BL.IServices;
using Nooshgaah.BL.ViewModels;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _products;

        public ProductService(IProductRepository products)
        {
            _products = products;
        }

        public async Task<List<ProductViewModel>> GetAllAsync()
        {
            var products = await _products.GetAllAsync();

            return products
                    .Select(p => (ProductViewModel)p)
                    .ToList();
        }

        public List<ProductViewModel> Search(List<ProductViewModel> products,string search)
        {
            return products
                    .Where(p => p.Title.Contains(search,
                    StringComparison.OrdinalIgnoreCase))
                    .ToList();
        }
        
    }

}
