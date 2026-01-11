using FluentValidation;

namespace Application.Validations
{
    public static class ValidationTool
    {
        public static bool Validate(IValidator validator, object entity, out List<ValidationErrorModel> errors)
        {
            errors = Enumerable.Empty<ValidationErrorModel>().ToList();
            ValidationErrorModel model = null;
            var context = new ValidationContext<object>(entity);
            var result = validator.Validate(context);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    model = new ValidationErrorModel();
                    model.ErrorMessage = error.ErrorMessage;
                    model.ErrorCode = error.ErrorCode;
                    errors.Add(model);
                }
            }

            return result.IsValid;
        }
    }
}
