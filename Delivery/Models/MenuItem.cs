using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class MenuItem
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        [MaxLength(120)] public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public bool IsAvailable { get; set; }

        public ICollection<ItemVariant> Variants { get; set; } = new List<ItemVariant>();
        public ICollection<ItemAddOn> AddOns { get; set; } = new List<ItemAddOn>();
    }
}
