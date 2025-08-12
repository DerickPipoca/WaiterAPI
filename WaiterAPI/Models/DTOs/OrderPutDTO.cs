namespace WaiterAPI.Models.DTOs
{
    public class OrderPutDTO
    {
        public string Description { get; set; }
        public long WaiterId { get; set; }
        public long TableId { get; set; }
        public List<DishQuantityDTO> OrderDishes { get; set; } = new();
    }
}