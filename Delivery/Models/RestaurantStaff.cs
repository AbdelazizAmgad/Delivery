using Delivery.Enums;

namespace Delivery.Models
{
    public class RestaurantStaff
    {
        public Guid Id { get; set; }
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public StaffRole StaffRole { get; set; }
    }
}
