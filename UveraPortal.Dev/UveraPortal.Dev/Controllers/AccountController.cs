using DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UveraPortal.Dev.ViewModels;

namespace UveraPortal.Dev.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<PortalUser> _signInManager;
        private readonly UserManager<PortalUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(SignInManager<PortalUser> signInManager, UserManager<PortalUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }


        #region Login

        [HttpGet]
        public IActionResult LogIn() => View();

        [HttpPost]
        public async Task<IActionResult> LogIn(LoginViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(viewModel.Email);

                if (user?.Email != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, viewModel.Password, viewModel.RememberMe, false);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    }
                }
                else
                    ModelState.AddModelError(string.Empty, "Account Not Exist");
            }
            return View(viewModel);
        }

        #endregion


        #region SignUp

        [HttpGet]
        public IActionResult SignUp() => View();

        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpViewModel viewModel)
        {
            //var testRolle1  = await _roleManager.CreateAsync(new IdentityRole("Guest"));
            //var testRolle2  = await _roleManager.CreateAsync(new IdentityRole("Owner"));
            if (ModelState.IsValid)
            {
                var user = new PortalUser
                {
                    UserName = viewModel.Email,
                    Email = viewModel.Email,
                    FirstName = viewModel.FirstName,
                    LastName = viewModel.LastName,
                    PhoneNumber = viewModel.PhoneNumber,
                };
                var result = await _userManager.CreateAsync(user, viewModel.Password);
                if (result.Succeeded)
                {
                    switch (viewModel.UserType)
                    {
                        case "Guest":
                            await _userManager.AddToRoleAsync(user, "Guest");
                            break;
                        case "Owner":
                            await _userManager.AddToRoleAsync(user, "Owner");
                            break;
                    }
                    return RedirectToAction("LogIn", "Account");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }
            else
                ModelState.AddModelError(string.Empty, "Invalid Sign Up Attempt.");

            return View(viewModel);
        }

        #endregion


        #region Forget Password

        [HttpGet]
        public IActionResult ForgotPassword() => View();


        #endregion
    }
}
