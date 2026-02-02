using Microsoft.AspNetCore.Identity;
using The_App.Models;

namespace The_App.Middleware
{
    public class UserStatusMiddleware
    {
        private readonly RequestDelegate _next;

        public UserStatusMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 1. Get Services manually from the RequestServices (Scoped)
            var userManager = context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
            var signInManager = context.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();

            if (context.User.Identity?.IsAuthenticated == true)
            {
                // 2. Fetch the user from the database to get the LATEST status
                var user = await userManager.GetUserAsync(context.User);

                if (user == null || user.Status == "Blocked")
                {
                    // 3. User is blocked - Kill the session!
                    await signInManager.SignOutAsync();

                    // Explicitly clear the cookie
                    context.Response.Cookies.Delete(".AspNetCore.Identity.Application");

                    // 4. Handle AJAX (Block/Delete buttons)
                    if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        context.Response.StatusCode = 401;
                        return;
                    }

                    // 5. Redirect with the error message
                    context.Response.Redirect("/Login/Login?error=blocked");
                    return;
                }
            }

            await _next(context);
        }
    }
}