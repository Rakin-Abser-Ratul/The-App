using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using The_App.Email;
using The_App.Models;

namespace The_App.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public LoginController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailSender = emailSender;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string error)
        {
            // 1. Capture the error into ViewBag immediately
            if (error == "blocked")
            {
                ViewBag.ErrorMessage = "Your account has been blocked. Please contact the administrator.";
            }

            // 2. ONLY redirect to Index if the user is logged in AND there is NO error
            // If 'error' has a value, we STAY on the login page to show the message
            if (User.Identity?.IsAuthenticated == true && string.IsNullOrEmpty(error))
            {
                return RedirectToAction("Index", "UserManagement");
            }

            return View(new LoginViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                // REQUIREMENT 5: Blocked users cannot login
                if (user.Status == "Blocked")
                {
                    ModelState.AddModelError(string.Empty, "Access denied. Your account is blocked.");
                    return View(model);
                }

                // isPersistent: model.RememberMe handles the "Remember Me" logic
                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName!,
                    model.Password,
                    isPersistent: model.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Update last login time (Requirement 3)
                    user.LastLoginTime = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);

                    return RedirectToAction("Index", "UserManagement");
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    Status = "Unverified"
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // 1. Generate the unique token from Identity
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                    // 2. Create the link that points to your ConfirmEmail action
                    var confirmationLink = Url.Action("ConfirmEmail", "Login",
                        new { userId = user.Id, token = token }, Request.Scheme);

                    // 3. Send it!
                    await _emailSender.SendEmailAsync(model.Email, "Confirm your account",
                        $"<div style='font-family: Arial;'><h2>Welcome!</h2><p>Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.</p></div>");

                    TempData["SuccessMessage"] = "Account created! Please check your inbox to verify your email.";
                    return RedirectToAction("Login","Login");
                }

                foreach (var error in result.Errors)
                {
                    if (!error.Code.Contains("DuplicateUserName"))
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            return View(model);
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            // If the user is already logged in, they don't need to register.
            // Send them straight to the Management Table.
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "UserManagement");
            }

            // Return the empty view to the user
            return View(new RegisterViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Clears the existing external/internal cookie
            await _signInManager.SignOutAsync();

            // Optional: Add a notification
            TempData["SuccessMessage"] = "You have been logged out successfully.";

            // Redirect to Login
            return RedirectToAction("Login", "Login");
        }
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return RedirectToAction("Login");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // Verify the token with Identity
            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                // REQUIREMENT: Flip status to Active upon clicking the link
                user.Status = "Active";
                await _userManager.UpdateAsync(user);

                TempData["SuccessMessage"] = "Email verified! Your account is now fully active.";
            }
            else
            {
                TempData["ErrorMessage"] = "Link expired or invalid.";
            }

            return RedirectToAction("Login");
        }
    }
}
