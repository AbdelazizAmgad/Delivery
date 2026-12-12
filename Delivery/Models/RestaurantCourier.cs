namespace Delivery.Models
{
    public class RestaurantCourier
    {
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        public Guid CourierId { get; set; }
        public Courier Courier { get; set; } = null!;
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
