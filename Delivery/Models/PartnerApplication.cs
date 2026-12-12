using Delivery.Enums;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class PartnerApplication
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        [MaxLength(150)]
        public string BusinessName { get; set; } = string.Empty;
        [MaxLength(50)]
        public string TaxRegNumber { get; set; } = string.Empty;
        public ApplicationStatus Status { get; set; }
        public DateTime? ReviewedAt { get; set; }

    }
}
