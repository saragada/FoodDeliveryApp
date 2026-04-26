using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.OrderDTOs;
using FoodDeliveryWbApi.Models;
using FoodDeliveryWbApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FoodDeliveryWbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class OrderController : ControllerBase
    {
        public readonly AppDbContext db;
        private readonly IorderService service;

        public OrderController(AppDbContext db, IorderService service)
        {
            this.db = db;
            this.service = service;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDTO order)
        {
            if (!ModelState.IsValid)   
            {
                return BadRequest(ModelState);
                
            }

            var response = await service.CreateOrderAsync(order);
            return Ok(response);

        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await service.GetOrderAsync(id);
            if (order == null)
                return NotFound();

            if (order.Status == OrderStatus.Delivered)
                return BadRequest("Cannot cancel a delivered order");

            order.Status = OrderStatus.Cancelled;
            await db.SaveChangesAsync(); // or via service
            return Ok(order); // return updated order DTO
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await service.GetAllOrdersAsync();
            return Ok(orders);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var response = await service.GetOrderAsync(id);
             return Ok(response);
        }

            [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateOrder(int id, OrderStatus orderStatus)
        {
            service.UpdateOrderAsync(id, orderStatus);
           
          
            return Ok("Order updated successfully");    

        }

    }








}

