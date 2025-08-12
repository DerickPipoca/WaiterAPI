namespace WaiterAPI.Models.DTOs
{
    public class WaiterDTO
    {
        public long Id { get; set; }
        public String Name { get; set; }
        public decimal Salary { get; set; }
        public string Phone { get; set; }
        public List<OrderWaiterDTO> Orders { get; set; }
    }
}