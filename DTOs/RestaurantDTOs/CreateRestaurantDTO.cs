using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.DTOs.RestaurantDTOs
{
    public class CreateRestaurantDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]

       
        public int Rating { get; set; }
    }
}
