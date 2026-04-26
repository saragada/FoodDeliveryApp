using FoodDeliveryWbApi.Data;
using FoodDeliveryWbApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryWbApi.Controllers
{
    [Authorize(Roles = "Customer")]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        public readonly AppDbContext db;
        public CustomerController(AppDbContext db)
        {
            this.db = db;

        }
        [HttpPost]

        public IActionResult CreateCustomer([FromBody] Customer customer)
        {
            Customer customer1 = new Customer();
            customer1.PhoneNumber = customer.PhoneNumber; ;
            customer1.Name = customer.Name;
            customer1.Address = customer.Address;

            db.Customers.Add(customer1);
            db.SaveChanges();

            return Ok(customer1);
        }

        [HttpGet]

        public IActionResult GetCustomers()
        {

            return Ok(db.Customers.Include(c => c.Orders).ThenInclude(o => o.OrderItems).ThenInclude(oi => oi.MenuItem).ToList());
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetCustomerByID(int id)
        {
            Customer customer = db.Customers.SingleOrDefault(customer => customer.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }
        [HttpPut]
        [Route("{id}")]
        public IActionResult PutCustomer(Customer customer, int id)
        {

            Customer customer1 = db.Customers.Find(id);
            if (customer1 == null)
            {
                return BadRequest();
            }
            else
            {
                customer1.CustomerId = id; ;
                customer1.Name = customer.Name;
                //  customer1.Address = customer.Address;
                customer1.PhoneNumber = customer.PhoneNumber;
                db.Customers.Update(customer1);
                db.SaveChanges();
                return Ok(customer1);

            }

        }
        [HttpDelete]
        [Route("{id}")]

        public IActionResult DeleteCustomer(int id)
        {
            Customer customer = db.Customers.SingleOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return BadRequest();
            }
            else
            {
                db.Customers.Remove(customer);
                db.SaveChanges();
                return Ok(customer);
            }

        }
    }
}
