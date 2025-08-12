using System.ComponentModel.DataAnnotations;
using WaiterAPI.Models.Base;

namespace WaiterAPI.Models
{
    public class Table : BaseModel
    {
        [Required]
        public int TableNum { get; set; }
        public int GuestMax { get; set; }

        public ICollection<Order> Orders { get; set; } = [];
    }
}