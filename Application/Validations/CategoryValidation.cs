using Application.DTOs.Input;
using FluentValidation;

namespace Application.Validations
{
    public class CategoryValidation : AbstractValidator<CategoryApp>
    {
        public CategoryValidation()
        {
            RuleFor(y => y.CategoryId).NotEmpty().GreaterThan(0).WithMessage("Id can't be empty or 0");
            RuleFor(z => z.Name).Matches(@"^\D+$").NotEmpty().WithMessage("Name can't be empty or digit");
        }
    }
}
