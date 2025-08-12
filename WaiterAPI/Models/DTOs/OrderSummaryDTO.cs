namespace WaiterAPI.Models.DTOs
{
    public class OrderSummaryDTO
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalValue { get; set; }
        public string Description { get; set; }
        public string WaiterName { get; set; }
        public int TableNum { get; set; }
    }
}