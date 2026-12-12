using Delivery.Enums;

namespace Delivery.Models
{
    public class CourierOrderOffer
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public Guid CourierId { get; set; }
        public Courier Courier { get; set; } = null!;
        public OfferStatus Status { get; set; }
        public DateTime OfferedAt { get; set; } = DateTime.UtcNow;
    }
}
