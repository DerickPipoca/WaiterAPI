using FluentValidation;
using WaiterAPI.Constants.Validation;
using WaiterAPI.Models.DTOs;

namespace WaiterAPI.Validators.Waiters
{
    public class CreateWaiterValidator : AbstractValidator<CreateWaiterDTO>
    {
        public CreateWaiterValidator()
        {
            RuleFor(waiter => waiter.Name)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.NAME_EMPTY);

            When(waiter => waiter.Name != null, () =>
            {
                RuleFor(dish => dish.Name)
                    .Length(3, 255)
                    .WithMessage(ResourceMessagesException.NAME_LENGTH);
            });

            RuleFor(waiter => waiter.Salary)
                .GreaterThanOrEqualTo(0)
                .WithMessage(ResourceMessagesException.SALARY_INVALID);

            RuleFor(waiter => waiter.Phone)
                .NotEmpty()
                .WithMessage(ResourceMessagesException.PHONE_EMPTY);

            When(waiter => !string.IsNullOrWhiteSpace(waiter.Phone), () =>
            {
                RuleFor(dish => dish.Phone)
                    .Length(8, 25)
                    .WithMessage(ResourceMessagesException.PHONE_LENGTH);
            });
        }
    }
}