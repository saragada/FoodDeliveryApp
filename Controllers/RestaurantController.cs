using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.RestaurantDTOs;
using FoodDeliveryWbApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryWbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        public readonly AppDbContext db;
        public RestaurantController(AppDbContext db)
        {
            this.db = db;
        }
        
       
        [HttpPost]
        public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantDTO restaurant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Restaurant restaurant1 = new Restaurant();
            restaurant1.Name = restaurant.Name; ;
            restaurant1.Address = restaurant.Address;

            restaurant1.Rating = restaurant.Rating;

            await db.Restaurants.AddAsync(restaurant1);
            await db.SaveChangesAsync();
            return Ok(new RestaurantResponseDTO
            {
                Name = restaurant1.Name,
                Address = restaurant1.Address,
                Rating = restaurant1.Rating,
                RestaurantId = restaurant1.RestaurantId
            });
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetRestaurant(int id)
        { 
            var restaurant =  await db.Restaurants.Where(res => res.RestaurantId == id).Select(res => new RestaurantResponseDTO
            {
                RestaurantId = res.RestaurantId,
                Name = res.Name,
                Address = res.Address,
                Rating = res.Rating,

            }).FirstOrDefaultAsync();
            if (restaurant != null)
            {
                return Ok(restaurant);
            }
            else
            {
                return NotFound();
            }


        }
        [HttpPost("RestaurantName")]
        public async Task<IActionResult> getRestaurantwithName(string name)
        {

            List<Restaurant> filteredRestaurants = new List<Restaurant>();

           
            List<Restaurant> restaurants = db.Restaurants.ToList();
            foreach(Restaurant restaurant in restaurants)
            {
               
                if(restaurant.Name.ToLower().Contains(name.ToLower()))
                {
                    filteredRestaurants.Add(restaurant);
                }

            }

            

            return Ok(filteredRestaurants);

        }

        [HttpGet]
        public async Task<IActionResult> GetRestaurants()
        {
            var restaurants = await db.Restaurants.Select(res=> new RestaurantResponseDTO
            { 
                RestaurantId =res.RestaurantId,
                Name = res.Name,
                Address = res.Address,
                Rating = res.Rating,

            }).ToListAsync();
            return Ok(restaurants);

        }
        [HttpPut("{id}")]
        public async Task<ActionResult> PutRestaurant(int id, [FromBody] UpdateRestaurantDTO dto)
        {
            Restaurant restaurant = await db.Restaurants.FindAsync(id);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }
            if (restaurant == null)
            {
                return NotFound();
            }
            else
            {

                restaurant.Address = dto.Address;
                restaurant.RestaurantId = id;
                restaurant.Rating = dto.Rating;
                restaurant.Name = dto.Name;
                db.Restaurants.Update(restaurant);
               await  db.SaveChangesAsync();
                return Ok();
            }

        }
        [HttpDelete]

        public async Task<IActionResult> DeleteRestaurant(int id)
        {
            Restaurant restaurant = db.Restaurants.Find(id);
            db.Restaurants.Remove(restaurant);
            await db.SaveChangesAsync();
            return Ok("Deleted Successfully");
        }





    }
}

