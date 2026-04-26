using FoodDeliveryWbApi.DTOs.RestaurantDTOs;

namespace FoodDeliveryWbApi.DTOs.MenuItemDTOs
{
    public class MenuItemResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public bool IsAvailable { get; set; }
        public string? ImageUrl { get; set; }

        public int RestaurantId { get; set; }
        public RestaurantResponseDTO? responseDTO { get; set; }
    }
}
