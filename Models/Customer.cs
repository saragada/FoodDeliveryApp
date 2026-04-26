using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public List<Order> Orders { get; set; }=new List<Order>();

    }
}
