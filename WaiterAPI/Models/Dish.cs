using WaiterAPI.Models.Base;
using WaiterAPI.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaiterAPI.Models
{
    public class Dish : BaseModel
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public required decimal Price { get; set; }

        public DishType? Type { get; set; } = null;
        public string ImagePath { get; set; }

        public ICollection<OrderDish> OrderDishes { get; set; } = [];
    }
}