using WaiterAPI.Enums;

namespace WaiterAPI.Models.DTOs
{
    public class CreateOrderDTO
    {
        public string Description { get; set; }
        public long WaiterId { get; set; }
        public long TableId { get; set; }
        public List<DishQuantityDTO> Dishes { get; set; } = new();
    }
}