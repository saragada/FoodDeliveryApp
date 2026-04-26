using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.OrderDTOs;
using FoodDeliveryWbApi.Models;
using FoodDeliveryWbApi.Repositories;

namespace FoodDeliveryWbApi.Services
{
    public class OrderService : IorderService
    {
       private readonly IOrderRepository Repository;
        private  readonly AppDbContext db;
       
        public OrderService( IOrderRepository repository, AppDbContext db) 
        { 
            this.Repository = repository;
            this.db = db;

        }
        public async Task<Order> CreateOrderAsync(CreateOrderDTO dto)
        {
            Order order = new Order
            {
                CustomerId = dto.CustomerId,
                Customer =db.Customers.SingleOrDefault(c => c.CustomerId == dto.CustomerId),
                RestaurantId = dto.RestaurantId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending
            };

            order.TotalAmount = 0;


            foreach ( OrderItemDTO orderItemDTO in dto.OrderItems)
            {

                MenuItem menuItem = db.MenuItems.Find(orderItemDTO.MenuItemId);
                if (menuItem.RestaurantId != order.RestaurantId)
                    throw new Exception("Item not found in the restuarant");
                if (menuItem == null)
                    throw new Exception("Menu item not found");
                OrderItem orderItem = new OrderItem
                {
                    Quantity = orderItemDTO.Quantity,
                    MenuItemId = orderItemDTO.MenuItemId,
                    MenuItem = menuItem,
                    
                    
                  

                };
                menuItem.Restaurant = db.Restaurants.SingleOrDefault(c => c.RestaurantId == order.RestaurantId);
                orderItem.Price = orderItem.Quantity * menuItem.Price;
                order.TotalAmount = orderItem.Price + order.TotalAmount;

                order.OrderItems.Add(orderItem);

            }
            var response = await Repository.CreateOrderAsync(order);
            return response;

            

        }

        public  async Task<List<OrderResponseDTO>> GetAllOrdersAsync()
        {
            return await Repository.GetAllOrderAsync();

        }
        public async Task<Order> GetOrderAsync(int id)
        {
            Order order = await Repository.GetOrderAsync(id);

            return (order);
        }

        public void UpdateOrderAsync(int id, OrderStatus status )
        {
            Order order = db.Orders.Find(id);
            if (order != null)
            {
                order.Status = status;

            }
            Repository.UpdateOrderAsync(order);









        }

        }






    }

