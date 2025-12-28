using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs;

public class CreateOrderDto
{
    [Required]
    public int ServiceId { get; set; }
    
    [Required]
    [Url]
    public string TargetUrl { get; set; } = string.Empty;
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
    
    public string? Notes { get; set; }
}

