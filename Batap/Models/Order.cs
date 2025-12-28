namespace Batap.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public string TargetUrl { get; set; } = string.Empty; // Link bài viết, video, etc.
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Processing, Completed, Failed, Cancelled
    public string? OrderId { get; set; } // ID từ hệ thống bên ngoài
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Service Service { get; set; } = null!;
}

