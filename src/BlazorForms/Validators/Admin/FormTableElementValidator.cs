using BlazorForms.Core.Validators.Admin;
using BlazorForms.Domain;
using FluentValidation;

namespace BlazorForms.Validators.Admin;

public class FormTableElementValidator : FormElementValidator<FormTableElement>
{
    public FormTableElementValidator()
    {
        RuleForEach(x => x.Elements)
            .SetInheritanceValidator(x =>
            {
                x.Add(new FormCheckboxElementValidator());
                x.Add(new FormDateElementValidator());
                x.Add(new FormFileElementValidator());
                x.Add(new FormLabelElementValidator());
                x.Add(new FormNumberElementValidator());
                x.Add(new FormRadioElementValidator());
                x.Add(new FormSelectElementValidator());
                x.Add(new FormTextareaElementValidator());
                x.Add(new FormTextElementValidator());
            })
           .When(x => !IsEntryMode(x));

        RuleForEach(x => x.ElementValues)
             .ForEach(x =>
             {
                 x.SetInheritanceValidator(x =>
                 {

                     x.Add(new FormCheckboxElementValidator());
                     x.Add(new FormDateElementValidator());
                     x.Add(new FormFileElementValidator());
                     x.Add(new FormLabelElementValidator());
                     x.Add(new FormNumberElementValidator());
                     x.Add(new FormRadioElementValidator());
                     x.Add(new FormSelectElementValidator());
                     x.Add(new FormTextareaElementValidator());
                     x.Add(new FormTextElementValidator());
                 });
             })
             .When(IsEntryMode);

        RuleFor(x => x.Elements)
            .Must(x => x.Count != 0)
            .WithMessage(x => string.Format("Tabelle '{0}' muss mindestens ein Element beinhalten", x.Name));
    }
}



