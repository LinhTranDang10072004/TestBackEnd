namespace Batap.Models;

public class Price
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int UserLevel { get; set; } // 1, 2, 3, 4
    public decimal PricePerUnit { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public Service Service { get; set; } = null!;
}

