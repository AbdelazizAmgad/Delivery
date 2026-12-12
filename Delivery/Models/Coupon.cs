using Delivery.Enums;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Coupon
    {
        public Guid Id { get; set; }
        [MaxLength(50)] public string Code { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
