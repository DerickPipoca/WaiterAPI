namespace WaiterAPI.Models.DTOs
{
    public class OrderDTO
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public string Waiter { get; set; }
        public int TableNum { get; set; }
        public List<DishInfoDTO> Dishes { get; set; }
        public decimal TotalValue { get; set; }
    }
}