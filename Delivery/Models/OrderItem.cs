namespace Delivery.Models
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;
        public Guid? VariantId { get; set; }
        public ItemVariant? Variant { get; set; }
        public decimal UnitPriceSnapshot { get; set; }
        public int Quantity { get; set; }

        public ICollection<OrderItemAddOn> AddOns { get; set; } = new List<OrderItemAddOn>();
    }
}
