using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Category
    {
        public Guid Id { get; set; }
        public Guid RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        [MaxLength(100)] public string Name { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }
}
