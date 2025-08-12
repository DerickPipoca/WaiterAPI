using WaiterAPI.Enums;

namespace WaiterAPI.Models.DTOs
{
    public class DishDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DishType? Type { get; set; }
        public string ImagePath { get; set; }
        public List<OrderInfoDTO> Orders { get; set; }
    }
}