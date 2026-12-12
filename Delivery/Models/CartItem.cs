namespace Delivery.Models
{
    public class CartItem
    {
        public Guid Id { get; set; }
        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = null!;
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;
        public Guid? VariantId { get; set; }
        public ItemVariant? Variant { get; set; }
        public int Quantity { get; set; }

        public ICollection<CartItemAddOn> AddOns { get; set; } = new List<CartItemAddOn>();
    }
}
