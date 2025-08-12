namespace WaiterAPI.Models.Base
{
    public class BaseModel
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Enabled { get; set; } = true;
    }
}