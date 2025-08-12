using System.ComponentModel.DataAnnotations;
using WaiterAPI.Models.Base;

namespace WaiterAPI.Models
{
    public class Order : BaseModel
    {
        [MaxLength(255)]
        public string Description { get; set; }

        public long WaiterId { get; set; }
        public Waiter Waiter { get; set; }

        public long TableId { get; set; }
        public Table Table { get; set; }

        public ICollection<OrderDish> OrderDishes { get; set; } = [];
    }
}