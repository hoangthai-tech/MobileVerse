using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileVerse.Models
{
    public class InventoryLog
    {
        [Key]
        public int LogId { get; set; }

        public int VariantId { get; set; }

        public int ChangeQuantity { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = null!; // IMPORT | EXPORT

        [MaxLength(255)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
