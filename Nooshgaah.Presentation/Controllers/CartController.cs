using Microsoft.AspNetCore.Mvc;
using Nooshgaah.BL.IServices;

namespace Nooshgaah.Presentation.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cart;

        public CartController(ICartService cart)
        {
            _cart = cart;
        }

        public async Task<IActionResult> Add(int Id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            await _cart.AddItemAsync(userId.Value, Id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var vm = await _cart.GetCartAsync(userId.Value);
            return View(vm);
        }
    }

}
