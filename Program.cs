using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SyncSyntax.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
}).AddEntityFrameworkStores<AppDbContext>();
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = " /Auth/AccessDenied";
    options.ExpireTimeSpan  = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
   var _userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
   var _roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string AdminEmail = "admin@gemail.com";
    string AdminPassword = "Admin";

    var existingAdminRole = await _roleManager.FindByNameAsync("Admin");

    if (existingAdminRole == null)
    {
        await _roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    var existingAdminUser = await _userManager.FindByEmailAsync(AdminEmail);
    if (existingAdminUser == null) {
        var adminUser = new IdentityUser { UserName = AdminEmail, Email = AdminEmail };
        await _userManager.CreateAsync(adminUser, AdminPassword);

        await _userManager.AddToRoleAsync(adminUser,"Admin");
    }

}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Post}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
