using WaiterAPI.Enums;

namespace WaiterAPI.Models.DTOs
{
    public class DishSummaryDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DishType? Type { get; set; }
        public string ImagePath { get; set; }
    }
}