using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using The_App.Email;
using The_App.Middleware;
using The_App.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1.Get the Connection String from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Register the DbContext to use SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// nota bene: This configuration allows any non-empty password
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    // Requirements: User can use any non-empty password (even one character)
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 1; // Set to 1 character
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredUniqueChars = 0;
    options.SignIn.RequireConfirmedEmail = false;

    // note: Ensure unique emails as per requirement
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();
builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    // IMPORTANT: This ensures the 'Blocked' status is detected on the very next click.
    // Setting this to zero means the app validates the user every time they move to a new page.
    options.ValidationInterval = TimeSpan.Zero;
});
builder.Services.ConfigureApplicationCookie(options =>
{
    // Points to LoginController.cs -> public IActionResult Login()
    options.LoginPath = "/Login/Login";

    // Points to wherever you handle access denied
    options.AccessDeniedPath = "/Login/Login";

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.Redirect("/Login/Login");
        return Task.CompletedTask;
    };
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<UserStatusMiddleware>();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
