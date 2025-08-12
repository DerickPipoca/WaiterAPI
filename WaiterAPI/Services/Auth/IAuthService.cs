using WaiterAPI.Models.Auth;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Services.Auth
{
    public interface IAuthService
    {
        Task<Login> RegisterUser(CreateLoginDTO loginDTO);
        Task<Login> LoginUser(LoginDTO loginDTO);
        string GenerateJwtToken(Login user);
    }
}