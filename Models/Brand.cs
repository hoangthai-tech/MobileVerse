using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MobileVerse.Models
{
    public class Brand
    {
        [Key]
        public int BrandId { get; set; }

        [Required]
        [MaxLength(100)]
        public string BrandName { get; set; } = null!;

        [MaxLength(255)]
        public string? LogoUrl { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
