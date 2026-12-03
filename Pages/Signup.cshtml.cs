using LightStoreAspNet.Data;
using LightStoreAspNet.Models;
using LightStoreAspNet.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LightStoreAspNet.Pages;

public class SignupModel : PageModel
{
    private readonly AppDbContext _db;

    public SignupModel(AppDbContext db) => _db = db;

    [BindProperty] public string? Name { get; set; }
    [BindProperty] public string? Email { get; set; }
    [BindProperty] public string? Phone { get; set; }
    [BindProperty] public string? City { get; set; }
    [BindProperty] public string? Password { get; set; }
    [BindProperty] public string? Confirm { get; set; }
    [BindProperty(Name = "terms")] public string? Terms { get; set; }

    public string? ErrorMessage { get; set; }
    public string MsgClass => ErrorMessage is not null ? "form-msg is-error" : "form-msg";

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var name = (Name ?? "").Trim();
        var email = (Email ?? "").Trim().ToLowerInvariant();
        var phone = (Phone ?? "").Trim();
        var city = (City ?? "").Trim();
        var password = Password ?? "";
        var confirm = Confirm ?? "";

        if (name.Replace(" ", "").Length < 3)
        {
            ErrorMessage = "Please enter your full name (at least 3 letters).";
            return Page();
        }
        if (email.Length < 5 || !email.Contains('@') || !email.Contains('.'))
        {
            ErrorMessage = "Please enter a valid email address, e.g. name@example.com.";
            return Page();
        }
        if (phone.Length < 9)
        {
            ErrorMessage = "Please enter a Saudi mobile number, e.g. 05XXXXXXXX.";
            return Page();
        }
        if (string.IsNullOrWhiteSpace(city))
        {
            ErrorMessage = "Please choose the city we should deliver to.";
            return Page();
        }
        if (password.Length < 8 || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            ErrorMessage = "Use at least 8 characters with one letter and one number.";
            return Page();
        }
        if (password != confirm)
        {
            ErrorMessage = "The two passwords do not match.";
            return Page();
        }
        // A plain HTML checkbox sends "on" when ticked.
        if (Terms is not ("on" or "true" or "1"))
        {
            ErrorMessage = "Please accept the terms of service to continue.";
            return Page();
        }

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ErrorMessage = "An account with this email already exists. Try logging in instead.";
            return Page();
        }

        var user = new UserAccount
        {
            FullName = name,
            Email = email,
            Phone = phone,
            City = city,
            PasswordHash = PasswordHasher.Hash(password)
        };

        // ---- INSERT into the database ----
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserEmail", user.Email);

        Response.Cookies.Append("light_last_signup", email, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            HttpOnly = true,
            SameSite = SameSiteMode.Lax
        });

        return RedirectToPage("/Account", new { welcome = 1 });
    }
}
