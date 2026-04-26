using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.DTOs.MenuItemDTOs
{
    public class CreateMenuItemDTO
    {
        [Required]
        public string Name { get; set; }

        [Range(1, 10000)]
        public int Price { get; set; }

        public bool IsAvailable { get; set; }
        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }

        [Required]
        public int RestaurantId { get; set; }
    }
}
