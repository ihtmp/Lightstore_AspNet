using LightStoreAspNet.Data;
using LightStoreAspNet.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LightStoreAspNet.Pages;

public class LoginModel : PageModel
{
    private readonly AppDbContext _db;

    public LoginModel(AppDbContext db) => _db = db;

    [BindProperty] public string? Email { get; set; }
    [BindProperty] public string? Password { get; set; }
    [BindProperty(Name = "remember")] public string? Remember { get; set; }

    public string? ErrorMessage { get; set; }
    public string MsgClass => ErrorMessage is not null ? "form-msg is-error" : "form-msg";

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var email = (Email ?? "").Trim().ToLowerInvariant();
        var password = Password ?? "";

        if (email.Length < 5 || !email.Contains('@') || password.Length < 8)
        {
            ErrorMessage = "Please enter a valid email address and a password of at least 8 characters.";
            return Page();
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            ErrorMessage = "Incorrect email or password. Use the demo account shown above.";
            return Page();
        }

        // ---- Session: keep the signed-in user for this browser session ----
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserEmail", user.Email);

        // ---- Cookie: optional "keep me signed in" for 30 days ----
        if (Remember is "on" or "true" or "1")
        {
            Response.Cookies.Append("light_user", user.Email, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            });
        }

        return RedirectToPage("/Account");
    }
}
