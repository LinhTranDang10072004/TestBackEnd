namespace Batap.Models;

public class Service
{
    public int Id { get; set; }
    public int ServiceCategoryId { get; set; }
    public string Name { get; set; } = string.Empty; // Tăng Like bài viết FB, Tăng Follow Tiktok, etc.
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; } // Giá cơ bản
    public string Unit { get; set; } = string.Empty; // đ/like, đ/view, etc.
    public int MinQuantity { get; set; } = 1;
    public int? MaxQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public string? Server { get; set; } // Server 1, Server 2, etc.
    public string? VideoUrl { get; set; } // Link YouTube video hướng dẫn
    public string? DetailContent { get; set; } // Nội dung chi tiết HTML hoặc Markdown
    public string? Slug { get; set; } // URL slug cho trang chi tiết
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ServiceCategory ServiceCategory { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Price> Prices { get; set; } = new List<Price>();
}

