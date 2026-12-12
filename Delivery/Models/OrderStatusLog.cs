using Delivery.Enums;

namespace Delivery.Models
{
    public class OrderStatusLog
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public OrderStatus Status { get; set; }
        public Guid ChangedByUserId { get; set; }
        public ApplicationUser ChangedByUser { get; set; } = null!;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
