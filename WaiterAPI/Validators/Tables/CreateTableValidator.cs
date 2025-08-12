using FluentValidation;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.Tables
{
    public class CreateTableValidator : AbstractValidator<CreateTableDTO>
    {
        public CreateTableValidator()
        {
            RuleFor(table => table.TableNum)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.TABLE_NUMBER_EMPTY);
            RuleFor(table => table.GuestMax)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.TABLE_GUEST_MAX_INVALID)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.TABLE_GUEST_MAX_GREATER_THAN_0);
        }
    }
} 