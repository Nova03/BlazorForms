using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;
using FluentValidation.Results;

namespace BlazorForms.Validators.Admin;

public class FormFileElementValidator : FormElementValidator<FormFileElement>
{
    public FormFileElementValidator()
    {
        RuleFor(x => x.Values)
            .Custom(ValidateValue)
            .When(IsEntryMode);
    }

    public void ValidateValue(List<FormFileElementFile> value, ValidationContext<FormFileElement> context)
    {
        var element = context.InstanceToValidate;

        if (IsValueRequired(element) && value.Count == 0)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, string.Format("{0} erfordert eine Datei.", element.Name)));
        }
    }
}
