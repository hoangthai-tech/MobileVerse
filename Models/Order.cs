using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileVerse.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey(nameof(Voucher))]
        public int? VoucherId { get; set; }
        public Voucher? Voucher { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [MaxLength(255)]
        public string ShippingAddress { get; set; } = null!;

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = null!;

        [MaxLength(50)]
        public string OrderStatus { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
