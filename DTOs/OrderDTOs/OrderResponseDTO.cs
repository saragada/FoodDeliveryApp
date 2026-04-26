namespace FoodDeliveryWbApi.DTOs.OrderDTOs
{
    public class OrderResponseDTO
    {
        public int OrderId { get; set; }
        public int TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public string RestaurantName { get; set; }

        public List<string> items { get; set; } = new List<string>();
    }
}
