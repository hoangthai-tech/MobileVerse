using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MobileVerse.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = null!;

        public bool IsDeleted { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
