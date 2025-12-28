using Microsoft.AspNetCore.Identity;

namespace Batap.Models;

public class User : IdentityUser
{
    public string? FullName { get; set; }
    public decimal Balance { get; set; } = 0;
    public int UserLevel { get; set; } = 1; // 1: Thường, 2: Cấp 2, 3: Cấp 3, 4: Cấp 4
    public decimal TotalDeposit { get; set; } = 0; // Tổng nạp để tính cấp thành viên
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Payment Info - Mỗi user có mã chuyển khoản riêng
    public string? PaymentAccountNumber { get; set; } // Số tài khoản riêng của user (tự động generate từ userId)
    public string? PaymentAccountName { get; set; } // Tên chủ tài khoản (lấy từ FullName)
    
    // Navigation properties
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

