using Delivery.Enums;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Refund
    {
        public Guid Id { get; set; }
        public Guid PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public decimal Amount { get; set; }
        public RefundType Type { get; set; }
        public RefundStatus Status { get; set; }
        [MaxLength(100)] public string? GatewayRefundRef { get; set; } 
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}
