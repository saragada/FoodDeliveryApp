using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.DTOs.RestaurantDTOs
{
    public class UpdateRestaurantDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }

        public int Rating { get; set; }
    }
}
