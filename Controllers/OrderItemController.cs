using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryWbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly AppDbContext context;

        public OrderItemController(AppDbContext context)
        {
            this.context = context;

        }

        [HttpGet("{id}/items")]
        public async Task<IActionResult> GetOrderItems(int id)
        {
            var items = await context.OrderItems
                .Where(o => o.OrderId == id)
                .Select(o => new
                {
                    o.OrderItemId,
                    o.Quantity,
                    o.Price
                })
                .ToListAsync();

            return Ok(items);
        }
    }
}
