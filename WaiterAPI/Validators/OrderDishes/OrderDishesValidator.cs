using FluentValidation;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Data;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.OrderDishes
{
    public class OrderDishesValidator : AbstractValidator<DishQuantityDTO>
    {
        public OrderDishesValidator(WaiterDbContext context)
        {
            var dishes = context.Dishes;
            RuleFor(dish => dish.DishId)
                .MustAsync(async (id, cancellation) => await dishes.AnyAsync(d => d.Id == id, cancellation))
                .WithMessage(ResourceMessagesException.ONE_OR_MORE_DISHES_NULL);

            RuleFor(dish => dish.Quantity)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.ONE_OR_MORE_DISHES_EMPTY);
        }
    }
}