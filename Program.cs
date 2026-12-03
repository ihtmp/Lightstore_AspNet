using LightStoreAspNet.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// When hosted (Render, Azure, Docker...) the platform provides the port in PORT.
// Locally the app keeps using http://localhost:8130 from appsettings.json.
var hostedPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(hostedPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{hostedPort}");
}

builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=lightstore.db"));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".LightStore.Session";
});

var app = builder.Build();

// Create the SQLite file and seed the demo catalogue / demo user on first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Cookie based "keep me signed in": rebuild the session from the light_user cookie.
app.Use(async (ctx, next) =>
{
    if (ctx.Session.GetString("UserEmail") is null)
    {
        var remembered = ctx.Request.Cookies["light_user"];
        if (!string.IsNullOrEmpty(remembered))
        {
            var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
            var user = db.Users.FirstOrDefault(u => u.Email == remembered);
            if (user is not null)
            {
                ctx.Session.SetInt32("UserId", user.Id);
                ctx.Session.SetString("UserName", user.FullName);
                ctx.Session.SetString("UserEmail", user.Email);
            }
        }
    }
    await next();
});

app.MapRazorPages();

// Small JSON endpoint used by js/main.js to show the session status badge on every page.
app.MapGet("/api/status", (HttpContext ctx) =>
{
    var visits = (ctx.Session.GetInt32("Visits") ?? 0) + 1;
    ctx.Session.SetInt32("Visits", visits);

    var name = ctx.Session.GetString("UserName");
    return Results.Json(new
    {
        loggedIn = name is not null,
        name,
        email = ctx.Session.GetString("UserEmail"),
        visits,
        theme = ctx.Request.Cookies["light_theme"] ?? "light",
        sessionId = ctx.Session.Id
    });
});

app.Run();
