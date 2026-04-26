using FoodDeliveryWbApi.Models;

namespace FoodDeliveryWbApi.Repositories
{
    public interface IOrderItemRepository
    {
        Task<OrderItem> GetOrderItemsAsync(int id);

    }
}
