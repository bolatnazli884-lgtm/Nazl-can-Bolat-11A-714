using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DilekKutusuApp.Data;
using DilekKutusuApp.Services;
using System.Linq; // 👈 TEK GERÇEK HATA BU

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddErrorDescriber<TurkceIdentityErrorDescriber>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated(); // Will create SQLite tables

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    // Create Roles
    string[] roleNames = { "Admin", "Student" };
    foreach (var roleName in roleNames)
    {
        if (!context.Roles.Any(r => r.Name == roleName))
        {
            roleManager.CreateAsync(new IdentityRole(roleName)).Wait();
        }
    }

    // Create Default Admin
    var adminEmail = "admin@okul.com";
    if (userManager.FindByEmailAsync(adminEmail).Result == null)
    {
        var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        var result = userManager.CreateAsync(admin, "Admin123").Result;
        if (result.Succeeded)
        {
            userManager.AddToRoleAsync(admin, "Admin").Wait();
        }
    }

    // Seed Categories
    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new DilekKutusuApp.Models.Category { Name = "Eğitim & Öğretim" },
            new DilekKutusuApp.Models.Category { Name = "Fiziksel Şartlar (Bina, Temizlik)" },
            new DilekKutusuApp.Models.Category { Name = "Sosyal Aktiviteler" },
            new DilekKutusuApp.Models.Category { Name = "İtiraf & Geri Bildirim" }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();