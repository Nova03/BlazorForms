namespace BlazorForms.Infrastructure.Extensions;

public static class FormExtensions
{
    extension (FormColumn column)
    {
        bool IsVisible()
        {
            if (!column.IsActive)
            {
                return false;
            }

            if (column.RuleType is not RuleType.Visible and not RuleType.VisibleRequired)
            {
                return true;
            }

            if (column.Rules.Count == 0)
            {
                return true;
            }
            return column.Rules.ValidateRules() && column.Elements.Any(x => x.IsVisible());
        }
    }

    extension (FormRow row)
    {
        bool IsVisible()
        {
            if (!row.IsActive)
            {
                return false;
            }

            if (row.RuleType is not RuleType.Visible and not RuleType.VisibleRequired)
            {
                return true;
            }

            if (row.Rules.Count == 0)
            {
                return true;
            }

            return row.Rules.ValidateRules() && row.Columns.Any(x => x.IsVisible());
        }
    }

    extension (FormElement element)
    {
        bool IsVisible()
        {
            if (!element.IsActive)
            {
                return false;
            }

            if (element.RuleType is not RuleType.Visible and not RuleType.VisibleRequired)
            {
                return true;
            }

            if (element.Rules.Count == 0)
            {
                return true;
            }

            return element.Rules.ValidateRules();
        }
    }
}
