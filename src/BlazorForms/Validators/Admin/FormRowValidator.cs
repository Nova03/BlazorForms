using FluentValidation;

namespace BlazorForms.Domain.Validators.Admin;

public class FormRowValidator : AbstractValidator<FormRow>
{
    public FormRowValidator(IValidator<FormColumn> formColumnValidator)
    {
        RuleForEach(x => x.Columns)
            .SetValidator(formColumnValidator);
    }
}
