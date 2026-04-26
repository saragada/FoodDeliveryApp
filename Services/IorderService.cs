using FoodDeliveryWbApi.DTOs.OrderDTOs;
using FoodDeliveryWbApi.Models;

namespace FoodDeliveryWbApi.Services
{
    public interface IorderService
    {
        Task<Order> CreateOrderAsync(CreateOrderDTO dto);

        Task<List<OrderResponseDTO>> GetAllOrdersAsync();
        Task<Order> GetOrderAsync(int id);

        void UpdateOrderAsync(int id,OrderStatus status);

            



    }
}
