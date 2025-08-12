using WaiterAPI.Models.Base;

namespace WaiterAPI.Models.Auth
{
    public class Login : BaseModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public long WaiterId { get; set; }
        public Waiter Waiter { get; set; }
    }
}