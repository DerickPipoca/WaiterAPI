namespace WaiterAPI.Models.DTOs
{
    public class OrderInfoDTO
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public string Waiter { get; set; }
        public int TableNum { get; set; }
    }
}