namespace WaiterAPI.Models.DTOs
{
    public class TableDTO
    {
        public long Id { get; set; }
        public int TableNum { get; set; }
        public int GuestMax { get; set; }
        public List<OrderTableDTO> Orders { get; set; }
    }
}