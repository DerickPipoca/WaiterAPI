using System.Security.Claims;

namespace WaiterAPI.Models.DTOs
{
    public class CreateLoginDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public long? WaiterId { get; set; }
    }
}