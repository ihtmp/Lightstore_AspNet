using LightStoreAspNet.Data;
using LightStoreAspNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LightStoreAspNet.Pages.Admin;

public class ProductsModel : PageModel
{
    private readonly AppDbContext _db;

    public ProductsModel(AppDbContext db) => _db = db;

    public List<Product> Items { get; set; } = new();
    public string? Query { get; set; }
    public Product? Editing { get; set; }
    public bool IsLoggedIn { get; set; }
    public string? Flash { get; set; }

    [BindProperty] public int ProductId { get; set; }
    [BindProperty] public string ProductName { get; set; } = "";
    [BindProperty] public string Category { get; set; } = "console";
    [BindProperty] public decimal Price { get; set; }
    [BindProperty] public string Description { get; set; } = "";
    [BindProperty] public string? Badge { get; set; }
    [BindProperty] public string? ImageUrl { get; set; }
    [BindProperty] public int Stock { get; set; } = 10;

    public async Task OnGetAsync(string? q, int? edit)
    {
        Query = q;
        IsLoggedIn = HttpContext.Session.GetString("UserName") is not null;
        Flash = TempData["AdminFlash"] as string;

        var query = _db.Products.AsQueryable();

        // ---- SEARCH / RETRIEVE ----
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Category.Contains(term));
        }

        Items = await query.OrderBy(p => p.Id).ToListAsync();

        if (edit is not null)
        {
            Editing = await _db.Products.FindAsync(edit.Value);
        }
    }

    private IActionResult? RequireLogin()
    {
        if (HttpContext.Session.GetString("UserName") is null)
        {
            TempData["AdminFlash"] = "Please log in first — writing to the database requires a session.";
            return RedirectToPage("/Login");
        }
        return null;
    }

    // ---- CREATE / INSERT ----
    public async Task<IActionResult> OnPostCreateAsync()
    {
        var gate = RequireLogin();
        if (gate is not null) return gate;

        if (string.IsNullOrWhiteSpace(ProductName))
        {
            TempData["AdminFlash"] = "Product name is required.";
            return RedirectToPage();
        }
        if (Price <= 0)
        {
            TempData["AdminFlash"] = "Price must be greater than zero.";
            return RedirectToPage();
        }

        var product = new Product
        {
            Name = ProductName.Trim(),
            Category = string.IsNullOrWhiteSpace(Category) ? "console" : Category.Trim(),
            Price = Price,
            Description = Description ?? "",
            Badge = string.IsNullOrWhiteSpace(Badge) ? null : Badge.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim(),
            Stock = Stock
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        TempData["AdminFlash"] = $"INSERT: added \"{product.Name}\" to the database (id {product.Id}).";
        return RedirectToPage();
    }

    // ---- UPDATE ----
    public async Task<IActionResult> OnPostUpdateAsync()
    {
        var gate = RequireLogin();
        if (gate is not null) return gate;

        var existing = await _db.Products.FindAsync(ProductId);
        if (existing is null)
        {
            TempData["AdminFlash"] = "Product not found.";
            return RedirectToPage();
        }

        existing.Name = string.IsNullOrWhiteSpace(ProductName) ? existing.Name : ProductName.Trim();
        existing.Category = string.IsNullOrWhiteSpace(Category) ? existing.Category : Category.Trim();
        existing.Price = Price > 0 ? Price : existing.Price;
        existing.Description = Description ?? existing.Description;
        existing.Badge = string.IsNullOrWhiteSpace(Badge) ? null : Badge.Trim();
        existing.ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim();
        existing.Stock = Stock;

        await _db.SaveChangesAsync();
        TempData["AdminFlash"] = $"UPDATE: saved changes to \"{existing.Name}\" (id {existing.Id}).";
        return RedirectToPage();
    }

    // ---- DELETE ----
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var gate = RequireLogin();
        if (gate is not null) return gate;

        var existing = await _db.Products.FindAsync(id);
        if (existing is not null)
        {
            _db.Products.Remove(existing);
            await _db.SaveChangesAsync();
            TempData["AdminFlash"] = $"DELETE: removed product id {id}.";
        }
        return RedirectToPage();
    }
}
