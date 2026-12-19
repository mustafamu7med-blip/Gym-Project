using Gym_Project.Entites.Identity;
using Gym_Project.MailHelpers;
using Gym_Project.Services.Interfaces;
using GymManagement.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Gym_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IEmailService emailService;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager ,IEmailService emailService)
                {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
        }


        #region Login

        [HttpGet , AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost , AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);

            var user = await userManager.FindByEmailAsync(login.Email);

            if (user is not null)
            {
                var result = await signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account locked try again later");
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid email or password");
            return View(login);
        }

        #endregion

        #region Logout

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        #endregion

        #region Access Denied

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion

        #region Forget Password

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                var restLink = Url.Action("ResetPassword", "Account", new { email = model.Email, token = token }, Request.Scheme);

                await emailService.SendEmailAsync(new MailHelpers.Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailTemplate.ResetPassword(user.FirstName , restLink)
                });

            }
            return RedirectToAction("CheckYourInbox");
        }

        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }


        [HttpGet]
        public IActionResult ResetPassword(string email , string token)
        {
            if (email is null || token is null) return BadRequest();
            return View(new ResetPasswordViewModel() { Email = email , Token = token});
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction("Login");

            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Changed Successfully";
                return RedirectToAction("Login");
            }
            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            return View(model);
        }
        #endregion
    }
}
