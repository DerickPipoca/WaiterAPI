using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Data;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.Orders
{
    public class CreateOrderValidator : AbstractValidator<CreateOrderDTO>
    {
        public CreateOrderValidator(WaiterDbContext context, IValidator<DishQuantityDTO> dishQuantityValidator)
        {
            RuleFor(order => order.Description)
                .MaximumLength(255)
                .WithMessage(ResourceMessagesException.LONG_DESCRIPTION);

            RuleFor(order => order.TableId)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.NULL_TABLE_ID)
                .MustAsync(async (tableId, cancellation) =>
                {
                    return await context.Tables.AnyAsync(table => table.Id.Equals(tableId), cancellation);
                })
                .WithMessage(ResourceMessagesException.TABLE_DOESNT_EXIST);

            RuleFor(order => order.WaiterId)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.NULL_WAITER_ID)
                .MustAsync(async (waiterId, cancellation) =>
                {
                    return await context.Waiters.AnyAsync(waiter => waiter.Id.Equals(waiterId), cancellation);
                })
                .WithMessage(ResourceMessagesException.WAITER_DOESNT_EXIST);

            RuleFor(order => order.Dishes)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.EMPTY_DISHES);

            RuleForEach(order => order.Dishes)
                .SetValidator(dishQuantityValidator);
        }
    }
}