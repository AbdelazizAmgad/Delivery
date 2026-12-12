using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class ItemAddOn
    {
        public Guid Id { get; set; }
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;

        [MaxLength(80)] public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
