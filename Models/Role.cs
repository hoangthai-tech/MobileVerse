using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MobileVerse.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = null!;

        public ICollection<User>? Users { get; set; }
    }
}
