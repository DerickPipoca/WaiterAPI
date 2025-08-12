using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Data;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.Auth
{
    public class RegisterValidator : AbstractValidator<CreateLoginDTO>
    {
        private readonly WaiterDbContext _context;

        public RegisterValidator(WaiterDbContext context)
        {
            _context = context;

            RuleFor(user => user.Username)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.NAME_EMPTY)
                .MustAsync(async (user, cancellation) =>
                {
                    bool usernameExists = await _context.Logins.AnyAsync(x => x.Username == user);
                    return !usernameExists;
                })
                .WithMessage(ResourceMessagesException.USERNAME_ALREADY_USED);

            RuleFor(dto => dto)
                .CustomAsync(async (dto, context, cancellation) =>
                {
                    if (dto.WaiterId == null || !await _context.Waiters.AnyAsync(x => x.Id == dto.WaiterId))
                    {
                        context.AddFailure(ResourceMessagesException.WAITER_DOESNT_EXIST);
                    }
                    else
                    {
                        if (await _context.Logins.AnyAsync(x => x.WaiterId == dto.WaiterId))
                        {
                            // Adiciona outra falha específica
                            context.AddFailure(ResourceMessagesException.WAITER_ALREADY_OWN);
                        }
                    }
                });

            When(user => user.Username != null, () =>
            {
                RuleFor(user => user.Username)
                    .Length(3, 255)
                    .WithMessage(ResourceMessagesException.NAME_LENGTH);
            });

            RuleFor(user => user.Role)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.ROLE_EMPTY);

            When(user => user.Role != null, () =>
            {
                RuleFor(user => user.Role.Length)
                    .GreaterThanOrEqualTo(2)
                    .LessThanOrEqualTo(100)
                    .WithMessage(ResourceMessagesException.ROLE_LENGTH);
            });



            RuleFor(user => user.Password)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.PASSWORD_EMPTY)
                .Length(6, 25)
                .WithMessage(ResourceMessagesException.PASSWORD_LENGTH_6_TO_25);

        }
    }
}