using Domain.Entities;
using FluentValidation;


namespace Application.Validations.ModelValidators
{
    public class TableValidator : AbstractValidator<RestaurantTable>
    {
        public TableValidator()
        {
            RuleFor(x => x.TableNumber)
                .GreaterThan(0).WithMessage("Table number must be greater than 0.");

            RuleFor(x => x.Seats)
                .GreaterThan(0).WithMessage("Seats must be greater than 0.");
        }
    }
}
