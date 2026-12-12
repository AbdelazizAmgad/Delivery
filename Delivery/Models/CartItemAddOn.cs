namespace Delivery.Models
{
    public class CartItemAddOn
    {
        public Guid Id { get; set; }
        public Guid CartItemId { get; set; }
        public CartItem CartItem { get; set; } = null!;
        public Guid AddOnId { get; set; }
        public ItemAddOn AddOn { get; set; } = null!;
    }
}
