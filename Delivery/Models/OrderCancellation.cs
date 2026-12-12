using Delivery.Enums;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class OrderCancellation
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public Guid CancelledByUserId { get; set; }
        public ApplicationUser CancelledByUser { get; set; } = null!;
        public CancellationStage StageAtCancel { get; set; }
        [MaxLength(255)] public string Reason { get; set; } = string.Empty;
        public DateTime CancelledAt { get; set; } = DateTime.UtcNow;
    }
}
