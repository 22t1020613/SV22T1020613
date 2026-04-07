using Microsoft.AspNetCore.Authentication.Cookies;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Shop;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Services
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// ✅ FIX SESSION (chỉ 1 lần)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 2️⃣ DB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string not found");
Configuration.Initialize(connectionString);

// 3️⃣ Auth
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// 4️⃣ Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.UseSession(); // ✅ chỉ 1 dòng

ApplicationContext.Configure(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Services.GetRequiredService<IWebHostEnvironment>(),
    app.Services.GetRequiredService<IConfiguration>());

app.UseAuthentication();
app.UseAuthorization();

// 5️⃣ Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();