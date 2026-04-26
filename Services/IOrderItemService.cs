using FoodDeliveryWbApi.Models;

namespace FoodDeliveryWbApi.Services
{
    public interface IOrderItemService
    {
        Task<List<OrderItem>> GetAllOrdersAsync();
    }
}
