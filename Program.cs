using Microsoft.EntityFrameworkCore;
using PolicyPro.Data;
using PolicyPro.Middleware;
using PolicyPro.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // CSRF protection globally on all POST forms
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

// ✅ MySQL with Pomelo — THIS is the key difference from Oracle
var connectionString = builder.Configuration.GetConnectionString("MySqlConnection")!;

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        connectionString,
        // Auto-detect MySQL server version (or specify: new MySqlServerVersion(new Version(8, 0, 36)))
        ServerVersion.AutoDetect(connectionString),
        mySqlOptions =>
        {
            // Retry on transient errors (network blips)
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        }
    )
);

// Register services
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<PremiumService>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// JWT from cookie → sets User.Identity
app.UseMiddleware<JwtCookieMiddleware>();

app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();