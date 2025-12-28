using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs
{
    public class TopupDto
    {
        [Required]
        [Range(1000, double.MaxValue, ErrorMessage = "Số tiền nạp tối thiểu là 1,000 VND")]
        public decimal Amount { get; set; }
        
        [StringLength(50)]
        public string? PaymentMethod { get; set; } = "bank_transfer"; // bank_transfer, momo
        
        [StringLength(20)]
        public string? Bank { get; set; } = "mb"; // mb, momo
        
        [StringLength(500)]
        public string? Note { get; set; }
    }
}

