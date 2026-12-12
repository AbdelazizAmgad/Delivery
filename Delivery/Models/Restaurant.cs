using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Delivery.Models
{
    public class Restaurant
    {
        public Guid Id { get; set; }
        public Guid OwnerUserId { get; set; }
        public ApplicationUser Owner { get; set; } = null!;

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;
        public bool IsOpen { get; set; }
        public ICollection<RestaurantStaff> Staff { get; set; } = new List<RestaurantStaff>();
        public ICollection<Category> Categories { get; set; } = new List<Category>();

        

    }
}
