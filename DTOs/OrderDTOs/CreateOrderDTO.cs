using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.DTOs.OrderDTOs
{
    public class CreateOrderDTO
    {
        [Required]
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }

        public List<OrderItemDTO> OrderItems { get; set; } = new List<OrderItemDTO>();  

    }
}
