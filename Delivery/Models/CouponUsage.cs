namespace Delivery.Models
{
    public class CouponUsage
    {
        public Guid Id { get; set; }
        public Guid CouponId { get; set; }
        public Coupon Coupon { get; set; } = null!;
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public DateTime UsedAt { get; set; } = DateTime.UtcNow;
    }
}
