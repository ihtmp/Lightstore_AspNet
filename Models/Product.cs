namespace LightStoreAspNet.Models;

/// <summary>A product row in the Light Store catalogue (SQLite table "Products").</summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "console";
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
    public string? Badge { get; set; }
    public string? ImageUrl { get; set; }
    public int Stock { get; set; } = 10;
}
