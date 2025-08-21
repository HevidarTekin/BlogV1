using BlogV1.Context;
using BlogV1.Identity;
using BlogV1.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BlogV1.Controllers
{
    public class AccountController(UserManager<BlogIdentityUser> userManager, SignInManager<BlogIdentityUser> SignInManager) : Controller
    {
        private readonly SignInManager<BlogIdentityUser> _SignInManager = SignInManager;

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
           
            if (model == null || string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("", "E-posta ve şifre alanları boş bırakılamaz.");
                return View(model);
            }

          
            var user = await userManager.FindByEmailAsync(model.Email);

          
            if (user != null)
            {
                var result = await _SignInManager.PasswordSignInAsync(user, model.Password, true, false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Admin");
                }
            }

            
            ModelState.AddModelError("", "Hatalı e-posta veya şifre.");
            return View(model);
        }
    }
}
