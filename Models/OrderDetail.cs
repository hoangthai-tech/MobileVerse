using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileVerse.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [ForeignKey(nameof(Order))]
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [ForeignKey(nameof(ProductVariant))]
        public int? VariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProductName_AtPurchase { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string VariantColor_AtPurchase { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string VariantRamRom_AtPurchase { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice_AtPurchase { get; set; }

        public int Quantity { get; set; }
    }
}
