using Delivery.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        public ApplicationRole Role { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    }
}
