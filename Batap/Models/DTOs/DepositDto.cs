using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs;

public class DepositDto
{
    [Required]
    [Range(100000, double.MaxValue, ErrorMessage = "Số tiền nạp tối thiểu là 100,000đ")]
    public decimal Amount { get; set; }
    
    [Required]
    public string PaymentMethod { get; set; } = "Bank Transfer";
    
    public string? TransactionCode { get; set; }
    
    public string? Notes { get; set; }
}

