using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.MenuItemDTOs;
using FoodDeliveryWbApi.DTOs.RestaurantDTOs;
using FoodDeliveryWbApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryWbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Customer")]
    public class MenuItemController : ControllerBase
    {
        public readonly AppDbContext db;
        public MenuItemController(AppDbContext db)
        {
            this.db = db;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateMenuItemDTO dto)
        {
            string? imagePath = null;

            // ✅ Handle Image Upload
            if (dto.ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                // Ensure folder exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(stream);
                }

                // Save path to DB
                imagePath = "/images/" + fileName;
            }

            // ✅ If no file, use ImageUrl (optional)
            if (string.IsNullOrEmpty(imagePath) && !string.IsNullOrEmpty(dto.ImageUrl))
            {
                imagePath = dto.ImageUrl;
            }

            // ✅ Create entity
            var menuItem = new MenuItem
            {
                Name = dto.Name,
                Price = dto.Price,
                IsAvailable = dto.IsAvailable,
                RestaurantId = dto.RestaurantId,
                ImageUrl = imagePath
            };

            db.MenuItems.Add(menuItem);
            await db.SaveChangesAsync();

            return Ok(menuItem);


        }
        [HttpGet]
        [Route("{RestaurantId}")]
        public async Task<IActionResult> GetmenuItemsByRestaurantId(int RestaurantId)
        {
            var menuitems = await db.MenuItems.Where(m=>m.RestaurantId== RestaurantId).Include(m=>m.Restaurant).Include(m=>m.OrderItems).ToListAsync();
            if (menuitems == null)
            {
                return NotFound();
            }
            return Ok(menuitems);

        }
       [HttpGet]
        public async Task<IActionResult> getMenuItems()
        {
            var menuitems = await db.MenuItems.ToListAsync();
            List<MenuItemResponseDTO> response = new List<MenuItemResponseDTO>();

            foreach (var menuItem in menuitems)
            {
                var item = new MenuItemResponseDTO
                {
                    Id = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    RestaurantId = menuItem.RestaurantId,
                    ImageUrl = menuItem.ImageUrl,
                   
                    IsAvailable = menuItem.IsAvailable

                };
                Restaurant restaurant = db.Restaurants.Find(item.RestaurantId);
                RestaurantResponseDTO dto = new RestaurantResponseDTO
                {
                    Address = restaurant.Address,
                    Name = restaurant.Name,
                    RestaurantId = restaurant.RestaurantId,
                    Rating = restaurant.Rating,

                };
                item.responseDTO= dto;
                response.Add(item);

            }

           
            return Ok(response);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(int id, UpdateMenuItemDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var item = await db.MenuItems.FindAsync(id);
            if (item == null)
                return NotFound();

            item.Name = dto.Name;
            item.Price = dto.Price;
            item.IsAvailable = dto.IsAvailable;
            item.ImageUrl = dto.Imageurl;

            await db.SaveChangesAsync();

            MenuItemResponseDTO response = new MenuItemResponseDTO
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                IsAvailable = item.IsAvailable,
                RestaurantId = item.RestaurantId,
                ImageUrl = item.ImageUrl,
            };
            response.responseDTO = await  db.Restaurants.Where(r => r.RestaurantId == response.RestaurantId).Select(restaurant => new RestaurantResponseDTO
            {
                RestaurantId = restaurant.RestaurantId,
                Name = restaurant.Name,
                Rating = restaurant.Rating,
                Address = restaurant.Address
            }).FirstOrDefaultAsync();
            return Ok(response);
            
           
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var item = await db.MenuItems.FindAsync(id);
            if (item == null)
                return NotFound();

            db.MenuItems.Remove(item);
            await db.SaveChangesAsync();

            return Ok("Menu item deleted successfully");
        }


    }
}
