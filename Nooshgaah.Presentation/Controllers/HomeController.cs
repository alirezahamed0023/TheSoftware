using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nooshgaah.BL.IServices;
using Nooshgaah.BL.Services;
using Nooshgaah.BL.ViewModels;
using Nooshgaah.DAL;
using Nooshgaah.Domain.Entities;
using Nooshgaah.Presentation.Models;
using System.Diagnostics;

namespace Nooshgaah.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService productService;
        public HomeController(IProductService productService) 
        {
            this.productService = productService;
        }

        public async Task<IActionResult> Index(string search)
        {

            var products = await productService.GetAllAsync();
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                products = productService.Search(products, search);
            }

            return View(products);

        }

    }
}
