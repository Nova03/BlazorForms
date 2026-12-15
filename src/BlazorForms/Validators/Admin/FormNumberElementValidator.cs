using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;
using FluentValidation.Results;

namespace BlazorForms.Validators.Admin;

public class FormNumberElementValidator : FormElementValidator<FormNumberElement>
{
    public FormNumberElementValidator()
    {
        RuleFor(x => x.MinValue)
            .Must((x, y) => x.MaxValue >= x.MinValue)
            .WithMessage("Der Mindestwert kann nicht größer sein, als der Maximalwert.")
            .When(x => x.MaxValue != 0);

        RuleFor(x => x.DecimalPlaces)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(5);

        RuleFor(x => x.Value)
            .Custom(ValidateValue)
            .When(IsEntryMode);
    }

    public void ValidateValue(decimal number, ValidationContext<FormNumberElement> context)
    {
        FormNumberElement element = context.InstanceToValidate;
        if (IsValueRequired(element) && number is 0)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} darf nicht 0 sein.", element.Name)));
        }
        else if (element.MinValue > 0 && number < element.MinValue)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} muss mindestens den Wert {1} betragen.", element.Name, element.MinValue)));
        }
        else if (element.MaxValue > 0 && number > element.MaxValue)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} kann maximal den Wert {1} betragen.", element.Name, element.MaxValue)));
        }

        if (number > 9999999999)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} darf nicht größer als 9999999999 sein.", element.Name)));
        }
    }
}
