using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.AuthDTOs;
using FoodDeliveryWbApi.Models;
using FoodDeliveryWbApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace FoodDeliveryWbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext db;
        private readonly JwtService jwtService;

        public AuthController(AppDbContext db, JwtService service)
        {
            this.db = db;
            this.jwtService = service;
        }
        [HttpPost("register")]

        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                User user = new User
                {
                    Username = dto.Username,
                    Password = dto.Password,
                    Role = "Customer"
                };
                await db.Users.AddAsync(user);
                await db.SaveChangesAsync();
                return Ok("User Registered");

            }
        }
        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = db.Users.FirstOrDefault(u => u.Username == dto.Username && u.Password == dto.Password);
            if (user == null)
            {
                return Unauthorized();
            }
            var token = jwtService.GenerateToken(user);

            return Ok(new
            {
                token =token
            });
            

        }

        }
}
