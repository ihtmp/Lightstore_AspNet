using LightStoreAspNet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LightStoreAspNet.Pages;

public class AccountModel : PageModel
{
    private readonly AppDbContext _db;

    public AccountModel(AppDbContext db) => _db = db;

    public bool LoggedIn { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public int Visits { get; set; }
    public string SessionId { get; set; } = "";
    public string Theme { get; set; } = "light";
    public string? LastVisitCookie { get; set; }
    public string? RememberedCookie { get; set; }
    public string? LastSignupCookie { get; set; }
    public List<CookieInfo> Cookies { get; set; } = new();
    public int UserCount { get; set; }
    public int ProductCount { get; set; }
    public int MessageCount { get; set; }
    public bool JustSignedUp { get; set; }

    public record CookieInfo(string Name, string Value);

    public void OnGet(int? welcome)
    {
        JustSignedUp = welcome == 1;

        UserName = HttpContext.Session.GetString("UserName");
        UserEmail = HttpContext.Session.GetString("UserEmail");
        LoggedIn = UserName is not null;
        Visits = HttpContext.Session.GetInt32("Visits") ?? 0;
        SessionId = HttpContext.Session.Id;

        Theme = Request.Cookies["light_theme"] ?? "light";
        LastVisitCookie = Request.Cookies["light_last_visit"];
        RememberedCookie = Request.Cookies["light_user"];
        LastSignupCookie = Request.Cookies["light_last_signup"];

        Cookies = Request.Cookies
            .Select(c => new CookieInfo(c.Key, c.Value))
            .OrderBy(c => c.Name)
            .ToList();

        // Remember when this browser last opened the account page.
        var stamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Response.Cookies.Append("light_last_visit", stamp, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            SameSite = SameSiteMode.Lax
        });

        UserCount = _db.Users.Count();
        ProductCount = _db.Products.Count();
        MessageCount = _db.Messages.Count();
    }

    public IActionResult OnPostTheme(string theme)
    {
        theme = theme == "dark" ? "dark" : "light";
        Response.Cookies.Append("light_theme", theme, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = false,
            SameSite = SameSiteMode.Lax
        });
        return RedirectToPage("/Account");
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete("light_user");
        return RedirectToPage("/Account");
    }
}
