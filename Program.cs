using Microsoft.EntityFrameworkCore;
using SmartLeaveFlow.Data;
using SmartLeaveFlow.Middleware;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// SESSION
builder.Services.AddSession();

var app = builder.Build();

// 1️⃣ STATIC FILES FIRST
app.UseStaticFiles();

// 2️⃣ ROUTING
app.UseRouting();

// 3️⃣ SESSION (MUST BE HERE)
app.UseSession();

// 4️⃣ CUSTOM MIDDLEWARE (AFTER SESSION)
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<AuthMiddleware>();

// 5️⃣ AUTH (optional but recommended)
app.UseAuthentication();
app.UseAuthorization();

// 6️⃣ ROUTES
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();