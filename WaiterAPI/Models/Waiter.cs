using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WaiterAPI.Models.Auth;
using WaiterAPI.Models.Base;

namespace WaiterAPI.Models
{
    public class Waiter : BaseModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Salary { get; set; }

        public string Phone { get; set; }
        public ICollection<Order> Orders { get; set; } = [];

        public Login Login { get; set; }
    }
}