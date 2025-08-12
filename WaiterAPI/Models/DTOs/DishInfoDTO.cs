using WaiterAPI.Enums;

namespace WaiterAPI.Models.DTOs
{
    public class DishInfoDTO
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DishType? Type { get; set; }
        public string ImagePath { get; set; }
    }
}