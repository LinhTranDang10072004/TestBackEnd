using System.ComponentModel.DataAnnotations;

namespace Batap.Models.DTOs
{
    public class UpdateCategoryDto
    {
        [StringLength(100)]
        public string? Name { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public int? DisplayOrder { get; set; }
        
        public bool? IsActive { get; set; }
    }
}


