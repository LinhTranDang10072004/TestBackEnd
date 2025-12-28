using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs
{
    public class UpdateServiceDto
    {
        public int? ServiceCategoryId { get; set; }
        
        [StringLength(200)]
        public string? Name { get; set; }
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? BasePrice { get; set; }
        
        [StringLength(20)]
        public string? Unit { get; set; }
        
        [Range(1, int.MaxValue)]
        public int? MinQuantity { get; set; }
        
        public int? MaxQuantity { get; set; }
        
        public bool? IsActive { get; set; }
        
        public int? DisplayOrder { get; set; }
        
        [StringLength(100)]
        public string? Server { get; set; }
        
        [StringLength(500)]
        public string? VideoUrl { get; set; }
        
        public string? DetailContent { get; set; }
        
        [StringLength(200)]
        public string? Slug { get; set; }
        
        public List<UpdatePriceDto>? Prices { get; set; }
    }

    public class UpdatePriceDto
    {
        public int Id { get; set; } // 0 nếu là price mới
        
        [Range(1, 4)]
        public int? UserLevel { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? PricePerUnit { get; set; }
    }
}


