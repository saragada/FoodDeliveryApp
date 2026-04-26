using FoodDeliveryWbApi.DTOs.OrderDTOs;
using FoodDeliveryWbApi.Models;

namespace FoodDeliveryWbApi.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);

        Task<List<OrderResponseDTO>> GetAllOrderAsync();

        Task<Order> GetOrderAsync(int id);

        Task UpdateOrderAsync(Order order);


    }

    
}
