using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs
{
    public class CreateServiceDto
    {
        [Required]
        public int ServiceCategoryId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal BasePrice { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = "đ";
        
        [Range(1, int.MaxValue)]
        public int MinQuantity { get; set; } = 1;
        
        public int? MaxQuantity { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public int DisplayOrder { get; set; }
        
        [StringLength(100)]
        public string? Server { get; set; }
        
        [StringLength(500)]
        public string? VideoUrl { get; set; }
        
        public string? DetailContent { get; set; }
        
        [StringLength(200)]
        public string? Slug { get; set; }
        
        public List<CreatePriceDto>? Prices { get; set; }
    }

    public class CreatePriceDto
    {
        [Required]
        [Range(1, 4)]
        public int UserLevel { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal PricePerUnit { get; set; }
    }
}


