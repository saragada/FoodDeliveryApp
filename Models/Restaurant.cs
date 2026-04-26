using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.Models
{
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public int Rating { get; set; }

        public List<MenuItem> MenuItems { get; set; }= new List<MenuItem>();

    }
}
