using Application.DTOs.Input;
using FluentValidation;

namespace RestaurantMenuApp.Validations
{
    public class DishIngredientValidation : AbstractValidator<DishIngredientApp>
    {
        public DishIngredientValidation()
        {
            RuleFor(y => y.DishId).GreaterThan(0).NotEmpty();
            RuleFor(z => z.IngredientId).GreaterThan(0).NotEmpty();
            RuleFor(a => a.Quantity).GreaterThanOrEqualTo(0).NotEmpty();
        }
    }
}
