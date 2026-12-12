using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Review
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        [Range(1, 5)] public int Rating { get; set; }
        public string? Comment { get; set; } 
    }
}
