using eLearningAppMVC.Data;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.Models;
using eLearningAppMVC.Services;
using eLearningAppMVC.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("The 'Default' connection string is not configured.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddScoped<IImageUploadService, ImageUploadService>();
builder.Services.AddScoped<IHeroSlideService, HeroSlideService>();
builder.Services.AddScoped<IServiceCardService, ServiceCardService>();
builder.Services.AddScoped<IAboutSectionService, AboutSectionService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IInstructorService, InstructorService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ITestimonialService, TestimonialService>();
builder.Services.AddScoped<ISiteSettingService, SiteSettingService>();
builder.Services.AddScoped<IFooterLinkService, FooterLinkService>();
builder.Services.AddScoped<IGalleryImageService, GalleryImageService>();
builder.Services.AddScoped<ISectionHeadingService, SectionHeadingService>();
builder.Services.AddScoped<ISubscriberService, SubscriberService>();
builder.Services.AddScoped<IAdminUserService, AdminUserService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await SeedIdentityAsync(app.Services, app.Configuration);

app.Run();

static async Task SeedIdentityAsync(IServiceProvider services, IConfiguration configuration)
{
    var adminEmail = configuration["AdminAccount:Email"];
    var adminPassword = configuration["AdminAccount:Password"];
    var adminFullName = configuration["AdminAccount:FullName"];

    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword) || string.IsNullOrWhiteSpace(adminFullName))
    {
        throw new InvalidOperationException("AdminAccount:Email, AdminAccount:Password, and AdminAccount:FullName must be configured.");
    }

    await using var scope = services.CreateAsyncScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    foreach (var roleName in Enum.GetNames<Roles>())
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to create the '{roleName}' role: {errors}");
            }
        }
    }

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser is null)
    {
        adminUser = new AppUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = adminFullName
        };

        var userResult = await userManager.CreateAsync(adminUser, adminPassword);
        if (!userResult.Succeeded)
        {
            var errors = string.Join("; ", userResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to create the configured administrator: {errors}");
        }
    }

    foreach (var roleName in new[] { Roles.Admin.ToString(), Roles.SuperAdmin.ToString() })
    {
        if (await userManager.IsInRoleAsync(adminUser, roleName)) continue;

        var roleAssignmentResult = await userManager.AddToRoleAsync(adminUser, roleName);
        if (!roleAssignmentResult.Succeeded)
        {
            var errors = string.Join("; ", roleAssignmentResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to assign the {roleName} role to '{adminEmail}': {errors}");
        }
    }
}
