using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;
using FluentValidation.Results;

namespace BlazorForms.Validators.Admin;

public class FormCheckboxElementValidator : FormElementValidator<FormCheckboxElement>
{
    public FormCheckboxElementValidator()
    {
        RuleFor(x => x.Value)
            .Custom(ValidateValue)
            .When(IsEntryMode);
    }

    private void ValidateValue(bool value, ValidationContext<FormCheckboxElement> context)
    {
        FormCheckboxElement element = context.InstanceToValidate;
        if (IsValueRequired(element) && !value)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} muss ausgewählt sein.", element.Name)));
        }
    }


}
