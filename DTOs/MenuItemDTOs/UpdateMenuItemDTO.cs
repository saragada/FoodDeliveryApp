using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryWbApi.DTOs.MenuItemDTOs
{
    public class UpdateMenuItemDTO
    {
        [Required]
        public string Name { get; set; }

        [Range(1, 10000)]
        public int  Price { get; set; }


        public string? Imageurl { get;set; }    

        public bool IsAvailable { get; set; }
    }
}
