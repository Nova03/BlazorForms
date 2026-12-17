namespace BlazorForms.Infrastructure.Extensions;

public static class FormExtensions
{
    extension (FormColumn column)
    {
        public bool IsVisible()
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
        public bool IsVisible()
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
        public bool IsVisible()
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

    extension(Form form)
    {
        public void InitCopy()
        {
            foreach (var row in form.Rows)
            {
                row.Form = form;
                foreach (var column in row.Columns)
                {
                    column.Form = form;
                    column.Parent = row;
                    foreach (var element in column.Elements)
                    {
                        element.Form = form;
                        element.Parent = column;
                        foreach (var rule in element.Rules)
                        {
                            rule.Element = element;
                        }

                        if (element is FormTableElement elementTable)
                        {
                            foreach (var tableElement in elementTable.Elements)
                            {
                                tableElement.Form = form;
                                tableElement.Parent = column;
                            }
                        }
                    }
                }
            }
        }
    }
}
