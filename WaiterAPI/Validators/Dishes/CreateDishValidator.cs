using FluentValidation;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.Dishes
{
    public class CreateDishValidator : AbstractValidator<CreateDishDTO>
    {
        public CreateDishValidator()
        {
            RuleFor(dish => dish.Name)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.NAME_EMPTY);

            When(dish => dish.Name != null, () =>
            {
                RuleFor(dish => dish.Name)
                    .Length(3, 60)
                    .WithMessage(ResourceMessagesException.NAME_LENGTH);
            });

            RuleFor(dish => dish.Description)
                .MaximumLength(200)
                .WithMessage(ResourceMessagesException.LONG_DESCRIPTION);

            RuleFor(dish => dish.Price)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.PRICE_EMPTY)
                .GreaterThan(0)
                .WithMessage(ResourceMessagesException.PRICE_GREATER_THAN_0);
        }
    }
}