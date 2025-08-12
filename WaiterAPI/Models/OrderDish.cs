namespace WaiterAPI.Models
{
    public class OrderDish
    {
        public long OrderId { get; set; }
        public Order Order { get; set; }

        public long DishId { get; set; }
        public Dish Dish { get; set; }

        public int Quantity { get; set; }
    }
}