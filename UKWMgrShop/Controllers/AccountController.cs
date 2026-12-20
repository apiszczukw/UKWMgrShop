using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UKWMgrShop.Models.Users;

namespace UKWMgrShop.Controllers
{
    public class AccountController : Controller
    {
        UserManager<AppUser> userManager { get; }

        SignInManager<AppUser> signInManager { get; }

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }


        public async Task<IActionResult> Register()
        {
            AppUser user = await userManager.FindByNameAsync("TestUser");

            if (user == null)
            {
                user = new()
                {
                    UserName = "TestUser",
                    Email = "testuser@test.com",
                    FirstName = "Jan",
                    LastName = "Kowalski"
                };


                await userManager.CreateAsync(user, "Testtest123!");
            }

            return View();
        }

        public async Task<IActionResult> Login()
        {
            var result = await signInManager.PasswordSignInAsync("TestUser", "Testtest123", false, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.result = "Błąd logowania";
            }

            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
