using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.Models
{
    public class MenuItem
    {
       [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public int Price { get; set; }
        
        public bool IsAvailable { get; set; }
        public string ? ImageUrl { get; set; }

        // Foreign key
        public int RestaurantId { get; set; }

        [ForeignKey("RestaurantId")]
        public Restaurant? Restaurant { get; set; }

        public List<OrderItem>? OrderItems { get; set; } = new List<OrderItem>();
    }
}
