using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileVerse.Models
{
    public class ProductVariant
    {
        [Key]
        public int VariantId { get; set; }

        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }

        [MaxLength(20)]
        public string? Ram { get; set; }

        [MaxLength(20)]
        public string? Rom { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        [MaxLength(50)]
        public string SKU { get; set; } = null!;

        [MaxLength(255)]
        public string? Image { get; set; }

        public bool IsDeleted { get; set; }
    }
}
