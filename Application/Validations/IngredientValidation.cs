using Application.DTOs.Input;
using FluentValidation;

namespace RestaurantMenuApp.Validations
{
    public class IngredientValidation : AbstractValidator<IngredientApp>
    {
        public IngredientValidation()
        {
            RuleFor(y => y.Name).NotEmpty().Matches(@"^\D+$").WithMessage("Name should not be number and be empty");
            RuleFor(z => z.UnitPrice).NotEmpty().GreaterThan(0);
        }
    }
}
