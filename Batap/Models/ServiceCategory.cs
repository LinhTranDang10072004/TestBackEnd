namespace Batap.Models;

public class ServiceCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Facebook, Tiktok, Instagram, etc.
    public string Description { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<Service> Services { get; set; } = new List<Service>();
}

