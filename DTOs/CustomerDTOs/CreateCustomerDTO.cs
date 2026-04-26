using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.DTOs.CustomerDTOs
{
    public class CreateCustomerDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [StringLength(50)]
        public string Address { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

    }
}
