using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.OrderDTOs;
using FoodDeliveryWbApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace FoodDeliveryWbApi.Repositories
{

    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext context;

        public OrderRepository(AppDbContext context)
        {
            this.context = context;
        }

        public  async Task<Order> CreateOrderAsync(Order order)
        {
            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();
            return order;
        }
        public async Task<List<OrderResponseDTO>> GetAllOrderAsync() 
        {
            var response =  context.Orders.Include(o => o.Customer).Include(o=>o.Restaurant).Include(o=>o.OrderItems).ThenInclude(oi=>oi.MenuItem).
                Select(o=> new OrderResponseDTO
                {
                    OrderId = o.OrderId,
                    TotalAmount = o.TotalAmount,
                    CustomerName = o.Customer.Name,
                    RestaurantName = o.Restaurant.Name,
                    items = o.OrderItems.Select(i => i.MenuItem.Name).ToList()
                }).ToListAsync();


              

           return (await response);


        }
        public async Task UpdateOrderAsync( Order order)
        {
            context.Orders.Update(order);
            context.SaveChanges();

        }
        public async Task<Order> GetOrderAsync( int id)
        {
            var response = await context.Orders.
               Include(o => o.Customer)
               .Include(o => o.Restaurant)
               .Include(o => o.OrderItems)
               .ThenInclude(oi => oi.MenuItem).
              FirstOrDefaultAsync(o => o.OrderId == id);
            //Order order = await context.Orders.FindAsync(id);
           
            //order.Customer = await context.Customers.FindAsync(order.CustomerId);
            //order.Restaurant= await context.Restaurants.FindAsync(order.RestaurantId);  
            
            //List<OrderItem> orderItems= context.OrderItems.ToList();
            //foreach (OrderItem item in orderItems)
            //{
            //    if (order.OrderId == item.OrderId)
            //    {
            //        order.OrderItems.Add(item);
            //    }
            //}
               


            return (response);
        }

        
    }
}
