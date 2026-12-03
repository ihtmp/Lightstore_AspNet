using LightStoreAspNet.Models;
using LightStoreAspNet.Security;

namespace LightStoreAspNet.Data;

/// <summary>Creates the SQLite schema data the first time the app runs.</summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product { Name = "PlayStation 5 Pro", Category = "console", Price = 3299, Badge = "New", ImageUrl = "assets/img/ps5-pro.webp", Description = "8K-ready GPU, 2TB SSD and 4K/120 for the biggest exclusives.", Stock = 12 },
                new Product { Name = "Nintendo Switch 2", Category = "console", Price = 1899, Badge = "Hot", ImageUrl = "assets/img/switch-2.jpg", Description = "Play at 1080p handheld and 4K when docked to your TV.", Stock = 25 },
                new Product { Name = "Nintendo Switch OLED", Category = "console", Price = 1349, Badge = null, ImageUrl = "assets/img/switch-oled.jpg", Description = "The best screen Nintendo ever shipped, with a wide kickstand.", Stock = 18 },
                new Product { Name = "Steam Deck OLED 512GB", Category = "console", Price = 2499, Badge = "Sale", ImageUrl = "assets/img/steam-deck.jpg", Description = "Your Steam library in a 7.4-inch HDR OLED handheld.", Stock = 9 },
                new Product { Name = "PlayStation 4 Slim 1TB", Category = "console", Price = 999, Badge = "Sale", ImageUrl = "assets/img/ps4-slim.jpg", Description = "The cheapest way into the PlayStation library — perfect as a second console.", Stock = 7 },
                new Product { Name = "Light Forge RTX Build", Category = "pc", Price = 5499, Badge = "Custom", ImageUrl = "assets/img/gaming-pc.jpg", Description = "RTX 4070 Super, Ryzen 7, 32GB DDR5 and a 360mm AIO loop.", Stock = 5 },
                new Product { Name = "Light 27-inch QHD Monitor", Category = "gear", Price = 1199, Badge = null, ImageUrl = "assets/img/monitor.jpg", Description = "165Hz QHD panel with HDR400 and a height-adjustable stand.", Stock = 14 },
                new Product { Name = "Light Mechanical Keyboard", Category = "gear", Price = 349, Badge = null, ImageUrl = "assets/img/keyboard.jpg", Description = "Hot-swappable switches, PBT keycaps and per-key RGB.", Stock = 30 },
                new Product { Name = "Light Pro Wireless Mouse", Category = "gear", Price = 229, Badge = "Sale", ImageUrl = "assets/img/gaming-mouse.jpg", Description = "58g shell, 26K sensor and 90 hours of battery.", Stock = 40 }
            );
        }

        if (!db.Users.Any())
        {
            db.Users.Add(new UserAccount
            {
                FullName = "Demo Student",
                Email = "demo@lightstore.sa",
                Phone = "0500000000",
                City = "Jeddah",
                PasswordHash = PasswordHasher.Hash("Light1234")
            });
        }

        db.SaveChanges();
    }
}
