using Delivery.Enums;


namespace Delivery.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        public Guid DeliveryAddressId { get; set; }
        public UserAddress DeliveryAddress { get; set; } = null!;
        public Guid? CouponId { get; set; }
        public Coupon? Coupon { get; set; }
        public OrderStatus CurrentStatus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<OrderStatusLog> StatusLogs { get; set; } = new List<OrderStatusLog>();
        public OrderFinancial? Financial { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public OrderCancellation? Cancellation { get; set; }
    }
}
