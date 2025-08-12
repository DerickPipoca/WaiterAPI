using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Elfie.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Data;
using WaiterAPI.Exceptions;
using WaiterAPI.Models.Auth;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Settings;
using WaiterAPI.Validators.Auth;

namespace WaiterAPI.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly WaiterDbContext _context;
        private readonly IMapper _mapper;
        private readonly JwtSettings _jwtSettings;
        private readonly IValidator<CreateLoginDTO> _registerValidator;
        private readonly IValidator<LoginDTO> _loginValidator;

        public AuthService(
            IConfiguration configuration,
            WaiterDbContext context,
            IMapper mapper,
            IOptions<JwtSettings> jwtSettings,
            IValidator<CreateLoginDTO> registerValidator,
            IValidator<LoginDTO> loginValidator)
        {
            _configuration = configuration;
            _context = context;
            _mapper = mapper;
            _jwtSettings = jwtSettings.Value;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
        }

        public async Task<Login> RegisterUser(CreateLoginDTO loginDTO)
        {
            await ValidateRegister(loginDTO);

            var login = _mapper.Map<Login>(loginDTO);

            string hashPassword = BCrypt.Net.BCrypt.HashPassword(loginDTO.Password);

            login.Password = hashPassword;

            await _context.Logins.AddAsync(login);
            await _context.SaveChangesAsync();

            return login;
        }

        public async Task<Login> LoginUser(LoginDTO loginDTO)
        {
            var user = await _context.Logins.FirstOrDefaultAsync(x => x.Username.Equals(loginDTO.Username));

            await ValidateLogin(loginDTO, user);

            return user;
        }

        public string GenerateJwtToken(Login user)
        {
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Key);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]{
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("WaiterId", user.WaiterId.ToString())
                }),

                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);
            return tokenString;
        }

        private async Task ValidateRegister(CreateLoginDTO loginDTO)
        {
            var result = await _registerValidator.ValidateAsync(loginDTO);
            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }

        private async Task ValidateLogin(LoginDTO loginDTO, Login login)
        {
            var result = await _loginValidator.ValidateAsync(loginDTO);

            if (login == null)
            {
                result.Errors.Add(new FluentValidation.Results.ValidationFailure(string.Empty, ResourceMessagesException.CLIENT_NOT_FOUND));
            }
            else
            {
                bool isValid = BCrypt.Net.BCrypt.Verify(loginDTO.Password, login.Password);
                if (!isValid)
                    result.Errors.Add(new FluentValidation.Results.ValidationFailure(string.Empty, ResourceMessagesException.WRONG_PASSWORD_OR_USERNAME));
            }

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}