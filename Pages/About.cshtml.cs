using LightStoreAspNet.Data;
using LightStoreAspNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LightStoreAspNet.Pages;

public class AboutModel : PageModel
{
    private readonly AppDbContext _db;

    public AboutModel(AppDbContext db) => _db = db;

    [BindProperty] public string? Name { get; set; }
    [BindProperty] public string? Email { get; set; }
    [BindProperty(Name = "message")] public string? ContactBody { get; set; }

    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }
    public string MsgClass => SuccessMessage is not null
        ? "form-msg is-success"
        : (ErrorMessage is not null ? "form-msg is-error" : "form-msg");

    public void OnGet()
    {
        SuccessMessage = TempData["ContactOk"] as string;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var name = (Name ?? "").Trim();
        var email = (Email ?? "").Trim();
        var body = (ContactBody ?? "").Trim();

        if (name.Length < 3 || !email.Contains('@') || body.Length < 10)
        {
            ErrorMessage = "Please complete every field: your name, a valid email and a message of at least 10 characters.";
            return Page();
        }

        // ---- INSERT the contact message into the database ----
        _db.Messages.Add(new ContactMessage { Name = name, Email = email, Body = body });
        await _db.SaveChangesAsync();

        var first = name.Split(' ')[0];
        TempData["ContactOk"] = $"Thanks {first}! Your message was saved on the server. Our team replies within one business day.";
        return Redirect("/about.html#contact");
    }
}
