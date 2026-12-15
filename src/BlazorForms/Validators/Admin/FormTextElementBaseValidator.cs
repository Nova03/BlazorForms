using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;
using FluentValidation.Results;
using System.Text.RegularExpressions;

namespace BlazorForms.Validators.Admin;

public abstract class FormTextElementBaseValidator<T> : FormElementValidator<T> where T : FormTextElementBase
{
    public FormTextElementBaseValidator()
    {
        RuleFor(x => x.Value)
            .Custom(ValidateValue)
            .When(IsEntryMode);

        RuleFor(x => x.MinLength)
            .Must(ValidateMinLength)
            .WithMessage("Die Mindestlänge kann nicht größer sein, als der Maximallänge.");

        RuleFor(x => x.RegexPattern)
            .Must(ValidateRegexPattern)
            .WithMessage("Der Reguläre Ausdruck ist ungültig");

        RuleFor(x => x.RegexValidationMessage)
            .MaximumLength(150);

    }

    protected bool ValidateMinLength(FormTextElementBase element, int minLength)
    {
        if (element.MaxLength is 0)
        {
            return true;
        }

        return element.MaxLength >= minLength;
    }
    protected bool ValidateRegexPattern(string regexPattern)
    {
        if (string.IsNullOrWhiteSpace(regexPattern)) return true;

        try
        {
            Regex.Match("", regexPattern);
        }
        catch (ArgumentException)
        {
            return false;
        }

        return true;
    }

    public void ValidateValue(string text, ValidationContext<T> context)
    {
        T element = context.InstanceToValidate;
        if (IsValueRequired(element) && text.Length is 0)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("'{0}' darf nicht leer sein.", element.Name)));
        }
        else if (element.MinLength > 0 && text.Length < element.MinLength)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("'{0}' muss mindestens {1} Zeichen lang sein. Sie haben {2} Zeichen eingegeben.", element.Name, element.MinLength, text.Length)));
        }
        else if (element.MaxLength > 0 && text.Length > element.MaxLength)
        {
            context.AddFailure(new ValidationFailure(context.PropertyPath, String.Format("'{0}' kann maximal {1} Zeichen lang sein. Sie haben {2} Zeichen eingegeben.", element.Name, element.MaxLength, text.Length)));
        }

        if (element is FormTextElementBase textElement && !string.IsNullOrWhiteSpace(textElement.RegexPattern) && !string.IsNullOrWhiteSpace(text))
        {
            try
            {
                var match = Regex.Match(text, textElement.RegexPattern);

                if (!match.Success)
                {
                    context.AddFailure(new ValidationFailure(context.PropertyPath, string.IsNullOrWhiteSpace(textElement.RegexValidationMessage) ? "Die Eingabe hat ein falsches Format." : textElement.RegexValidationMessage));
                }
            }
            catch (ArgumentException)
            {
                // Can happen when REGEX get changed within the database
                context.AddFailure(new ValidationFailure(context.PropertyPath, "Der Reguläre Ausdruck ist ungültig"));
            }
        }
    }
}
