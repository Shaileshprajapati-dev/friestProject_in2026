using friestProject_in2026.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace friestProject_in2026.Controllers
{
    public class AccountController : Controller
    {

        private readonly SignInManager<Users> SignInManager;
        private readonly UserManager<Users> UserManager;
        private readonly RoleManager<IdentityRole> RoleManager;

        public AccountController(SignInManager<Users> signInManager, UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
        {
            SignInManager = signInManager;
            UserManager = userManager;
            RoleManager = roleManager;
        }

        public IActionResult Resitration()
        {
            return View();
        }

        [HttpGet]   

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Users users)
        {
            if (users != null)
            {
                var urs = await UserManager.FindByEmailAsync(users.Email);
                if (urs != null)
                {
                    var result = await SignInManager.PasswordSignInAsync(urs.UserName, users.PasswordHash, false, false);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                      TempData["MsgError"] = "Invalid Login Attempt";
                    }
                }
                else
                {
                    TempData["MsgError"] = "Invalid Email Id";
                }
            }
            else
            {
                TempData["MsgError"] = "Something Went Wrong";

            }

            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
