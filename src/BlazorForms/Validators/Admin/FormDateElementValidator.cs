using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;
using FluentValidation.Results;

namespace BlazorForms.Validators.Admin;

public class FormDateElementValidator : FormElementValidator<FormDateElement>
{
    public FormDateElementValidator()
    {
        RuleFor(x => x.MaxDate)
            .Must((x, y) => x.MaxDate.Date >= x.MinDate.Date)
            .WithMessage("Der Mindestwert kann nicht größer sein, als der Maximalwert.")
            .When(x => x.MaxDate != default);

        RuleFor(x => x.Value)
            .Custom(ValidateValue)
            .When(IsEntryMode);
    }

    public void ValidateValue(DateTime date, ValidationContext<FormDateElement> context)
    {
        FormDateElement element = context.InstanceToValidate;
        if (IsValueRequired(element) && date == default)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("Bitte geben Sie für {0} ein Datum an.", element.Name)));
        }
        else if (element.MinDate != default && date.Date < element.MinDate.Date)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} muss größer oder gleich {1} sein.", element.Name, element.MinDate.ToShortDateString())));
        }
        else if (element.MaxDate != default && date.Date > element.MaxDate.Date)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("{0} muss kleiner oder gleich {1} sein.", element.Name, element.MaxDate.ToShortDateString())));
        }
    }
}
