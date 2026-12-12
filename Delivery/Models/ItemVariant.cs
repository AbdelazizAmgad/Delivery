using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class ItemVariant
    {
        public Guid Id { get; set; }
        public Guid MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;

        [MaxLength(60)] public string Name { get; set; } = string.Empty;
        public decimal PriceDelta { get; set; }
    }
}
