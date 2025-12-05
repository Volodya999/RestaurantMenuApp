using Application.DTOs.Input;
using FluentValidation;

namespace RestaurantMenuApp.Validations
{
    public class DishValidations : AbstractValidator<DishApp>
    {
        public DishValidations()
        {
            RuleFor(y => y.CategoryId).GreaterThan(0).NotEmpty().WithMessage("CategordyId must be greater then 0 and can't be empty");
            RuleFor(z => z.SalePrice).GreaterThanOrEqualTo(0).NotEmpty().WithMessage("Price can't be greater then 0 and empty");
            RuleFor(a => a.Name).NotEmpty().Matches(@"^\D+$").WithMessage("Name should not be number and be empty");
        }
    }
}
