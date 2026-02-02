using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using The_App.Models;


namespace The_App.Controllers
{
    [Authorize]
    public class UserManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        // Constructor to inject the UserManager
        public UserManagementController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch users and sort: newest Login first
            var users = await _userManager.Users
                .OrderByDescending(u => u.LastLoginTime)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> BlockUsers(List<string> ids)
        {
            foreach (var id in ids)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    user.Status = "Blocked";

                    // NOTA BENE: This line is the "Kill Switch." 
                    // It changes the ID inside the database so the browser's current cookie becomes invalid.
                    await _userManager.UpdateSecurityStampAsync(user);

                    await _userManager.UpdateAsync(user);
                }
            }
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> UnblockUsers(List<string> ids)
        {
            foreach (var id in ids)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user != null)
                {
                    // Check the existing EmailConfirmed property
                    // to decide the correct status
                    user.Status = user.EmailConfirmed ? "Active" : "Unverified";

                    await _userManager.UpdateAsync(user);
                }
            }
            return Ok();
        }

        [HttpPost]
    public async Task<IActionResult> DeleteUsers(List<string> ids)
    {
        foreach (var id in ids)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
        }
        return Ok();
    }
}
}