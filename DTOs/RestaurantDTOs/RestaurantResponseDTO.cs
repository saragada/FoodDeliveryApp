using FoodDeliveryWbApi.Models;

namespace FoodDeliveryWbApi.DTOs.RestaurantDTOs
{
    public class RestaurantResponseDTO
    {
        public int RestaurantId { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public int Rating { get; set; }


        //public List<MenuItem> menuItems { get; set; } = new List<MenuItem>();
    }
}
