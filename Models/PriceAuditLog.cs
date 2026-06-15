using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileVerse.Models
{
    public class PriceAuditLog
    {
        [Key]
        public int AuditId { get; set; }

        public int VariantId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? NewPrice { get; set; }

        public DateTime ModifiedAt { get; set; } = DateTime.Now;
    }
}
