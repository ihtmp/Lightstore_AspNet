namespace LightStoreAspNet.Models;

/// <summary>A message sent from the About us contact form (SQLite table "Messages").</summary>
public class ContactMessage
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
