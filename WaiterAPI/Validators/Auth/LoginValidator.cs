using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Data;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.Auth
{
    public class LoginValidator : AbstractValidator<LoginDTO>
    {
        private readonly WaiterDbContext _context;
        public LoginValidator(WaiterDbContext context)
        {
            _context = context;

            RuleFor(user => user.Username)
                .NotNull()
                .WithMessage(ResourceMessagesException.NAME_EMPTY);

            RuleFor(user => user.Password)
                .NotNull()
                .WithMessage(ResourceMessagesException.PASSWORD_EMPTY);

        }
    }
}