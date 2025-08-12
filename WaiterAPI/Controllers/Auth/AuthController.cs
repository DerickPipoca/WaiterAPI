using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaiterAPI.Constants;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Services.Auth;

namespace WaiterAPI.Controllers.Auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;

        /// <summary>
        /// Faz o login do usuário.
        /// </summary>
        /// <param name="request">Usuário e senha</param>
        /// <returns>Token para autenticação</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO request)
        {
            var login = await _authService.LoginUser(request);

            if (login == null)
                return Unauthorized(new { message = "Usuário ou senha inválidos." });

            var tokenString = _authService.GenerateJwtToken(login);

            return Ok(new { token = tokenString });
        }

        /// <summary>
        /// Cria um novo usuário.
        /// </summary>
        /// <param name="request">Usuário e senha</param>
        /// <returns>Token para autenticação</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = $"{AppRoles.Admin}")]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateLoginDTO request)
        {
            var login = await _authService.RegisterUser(request);

            if (login == null)
                return Unauthorized(new { message = "Usuário ou senha inválidos." });

            var tokenString = _authService.GenerateJwtToken(login);

            return Ok(new { token = tokenString });
        }
    }
}