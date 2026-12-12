namespace Delivery.Models
{
    public class OrderItemAddOn
    {
        public Guid Id { get; set; }
        public Guid OrderItemId { get; set; }
        public OrderItem OrderItem { get; set; } = null!;
        public Guid AddOnId { get; set; }
        public ItemAddOn AddOn { get; set; } = null!;
        public decimal PriceSnapshot { get; set; }
    }
}
