using friestProject_in2026.Data;
using friestProject_in2026.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication();
builder.Services.AddSession();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Users, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// create scope to Access services

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<Users>>();

        string[] ar = { "Admin", "User" };
        foreach (var r in ar)
        {
            var roleExist = await roleManager.RoleExistsAsync(r);
            if (roleExist == false)
            {
                await roleManager.CreateAsync(new IdentityRole(r));
            }
        }
        // create admin user
        string UserEmail = "admin@abc.com";
        string UserPassword = "Admin@123";
        var UserExits = await userManager.FindByEmailAsync(UserEmail);
        if (UserExits == null)
        {
            Users user = new Users()
            {
                UserName = UserEmail,
                Email = UserEmail,
                EmailConfirmed = true,
            };
            var result = await userManager.CreateAsync(user, UserPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Admin");
            }
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }

}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();


app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
