using Microsoft.AspNetCore.Mvc;
using Nooshgaah.BL.IServices;
using Nooshgaah.BL.ViewModels;
using Nooshgaah.Domain.Entities;

namespace Nooshgaah.Presentation.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            await _auth.SendOtpAsync(model.PhoneNumber, model.FullName);

            return RedirectToAction(
                nameof(VerifyOtp),
                model);
        }

        public IActionResult VerifyOtp(LoginViewModel model)
            => View(new VerifyOtpViewModel
            {
                PhoneNumber = model.PhoneNumber,
                Name = model.FullName
            });

        [HttpPost]
        public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
        {
            try
            {

                var userId = await _auth.VerifyOtpAsync(
                    model.PhoneNumber,
                    model.Code,
                    model.Name);

                HttpContext.Session.SetInt32("UserId", userId);
                return RedirectToAction("Index", "Home");
            }
            catch
            {
                ModelState.AddModelError("", "کد وارد شده معتبر نمیباشد");
                return View(model);
            }
        }
    }

}
