using Delivery.Enums;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        [MaxLength(100)] public string TransactionRef { get; set; } = string.Empty;
    }
}
