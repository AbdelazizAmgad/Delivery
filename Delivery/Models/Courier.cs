using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Courier
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        [MaxLength(50)] public string VehicleType { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
    }
}
