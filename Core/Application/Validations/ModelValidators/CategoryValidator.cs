using Domain.Entities;
using FluentValidation;


namespace Application.Validations.ModelValidators
{
    public class CategoryValidation : AbstractValidator<Category>
    {
        public CategoryValidation()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Category name is required.");
        }
    }
}
