using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;
using FluentValidation.Results;

namespace BlazorForms.Validators.Admin;

public abstract class FormElementWithOptionsValidator<T> : FormElementValidator<T> where T : FormElementWithOptions
{
    public FormElementWithOptionsValidator()
    {
        RuleFor(x => x.Options)
            .Must(x => x.Count != 0)
            .WithMessage("Bitte geben Sie dem Element mindestens eine Option");

        RuleFor(x => x.Value)
            .Custom(ValidateValue)
            .When(IsEntryMode);
    }

    protected virtual void ValidateValue(string value, ValidationContext<T> context)
    {
        T element = context.InstanceToValidate;
        if (IsValueRequired(element) && value.Length is 0)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, string.Format("{0} erfordert eine ausgewählte Option.", element.Name)));
        }
    }
}
