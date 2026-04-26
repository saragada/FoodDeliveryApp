using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.DTOs.CustomerDTOs;
using FoodDeliveryWbApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryWbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerDTOController : ControllerBase
    {
        private readonly AppDbContext db;

        public CustomerDTOController(AppDbContext _db)
        {
            db = _db;
        }
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            List<Customer> customers = await db.Customers.ToListAsync();
            List<CustomerResponseDTO> response = new List<CustomerResponseDTO>();
            foreach (Customer customer in customers)
            {
                CustomerResponseDTO dto = new CustomerResponseDTO
                {
                    CustomerId = customer.CustomerId,
                    Name = customer.Name,
                    Address = customer.Address,
                    PhoneNumber = customer.PhoneNumber,
                };
                response.Add(dto);

            }
            return Ok(response);
        

        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomers(CreateCustomerDTO createCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }
            Customer customer = new Customer
            {
                PhoneNumber = createCustomer.PhoneNumber,
                Name = createCustomer.Name,
                Address = createCustomer.Address,
            };
           await db.Customers.AddAsync(customer);
           await  db.SaveChangesAsync();
            var response = new CustomerResponseDTO
            {
                CustomerId = customer.CustomerId,
                Name = customer.Name,
                Address = customer.Address,
                PhoneNumber = customer.PhoneNumber,
            };
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerByID(int id)
        {
            var customer = db.Customers.Where(c => c.CustomerId == id).Select(c => new CustomerResponseDTO
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
               Address = c.Address,
                PhoneNumber = c.PhoneNumber,

            }).FirstOrDefault();
            if(customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> PutCustomerByID(int id, UpdateCustomerDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }

            Customer customer =await  db.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            else
            {
                customer.Address = dto.Address;
                customer.PhoneNumber = dto.PhoneNumber;
                customer.Name = dto.Name;
                db.Customers.Update(customer);
               await  db.SaveChangesAsync();
                return Ok(new CustomerResponseDTO
                {
                    CustomerId = customer.CustomerId,
                    Name = customer.Name,
                    Address = customer.Address,
                    PhoneNumber = customer.PhoneNumber
                });

            }
        }
        [HttpDelete]
        [Route("{id}")]

        public async  Task<IActionResult> DeleteCustomer(int id)
        {
            Customer customer = await db.Customers.SingleOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null)
            {
                return BadRequest();
            }
            else
            {
                db.Customers.Remove(customer);
                await db.SaveChangesAsync();
                return Ok(customer);
            }

        }






    }
}
