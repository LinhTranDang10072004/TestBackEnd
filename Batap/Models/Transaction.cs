namespace Batap.Models;

public class Transaction
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Deposit, Withdraw, Order, Refund
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Cancelled
    public string? PaymentMethod { get; set; } // Bank Transfer, Momo, etc.
    public string? TransactionCode { get; set; } // Mã giao dịch ngân hàng
    public string? ReferenceCode { get; set; } // Mã tham chiếu duy nhất cho mỗi user (format: TOPUP-{userId}-{timestamp}-{random})
    public string? Bank { get; set; } // mb (MB Bank), momo, etc.
    public string? Notes { get; set; }
    public string? ConfirmedBy { get; set; } // Admin user ID who confirmed
    public DateTime? ConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
}

