namespace BlazorForms.Domain;

public class FormColumn : IDbModel<Guid>, IHasSortableElement, IHasRuleSet, IHasTabs<FormColumnTabs>
{
    public Guid ColumnId { get; set; }
    public Guid FormId { get; set; }
    public Guid RowId { get; set; }
    public bool IsActive { get; set; } = true;
    public RuleType RuleType { get; set; }
    public int SortOrder { get; set; }
    public List<FormElement> Elements { get; set; } = [];
    public List<Rule> Rules { get; set; } = [];
    [IgnoreModificationCheck]
    public FormRow? Parent { get; set; }
    [IgnoreModificationCheck]
    public Form? Form { get; set; }
    [IgnoreModificationCheck]
    public FormColumnTabs ActiveTab { get; set; }
    public Guid GetIdentifier() => ColumnId;

    public FormColumn()
    {

    }

    public FormColumn(Form form)
    {
        Form = form;
    }
    public Dictionary<string, object?> GetParameters()
    {
        return new Dictionary<string, object?>
            {
                { "COLUMN_ID", ColumnId },
                { "FORM_ID", FormId },
                { "ROW_ID", RowId },
                { "IS_ACTIVE", IsActive},
                { "RULE_TYPE", RuleType.ToString() },
                { "SORT_ORDER", SortOrder }
            };
    }
    public IEnumerable<FormElement> GetElements()
    {
        foreach (var element in Elements)
        {
            yield return element;
        }
    }

    public bool IsVisible()
    {
        if (!IsActive)
        {
            return false;
        }

        if (RuleType is not RuleType.Visible and not RuleType.VisibleRequired)
        {
            return true;
        }

        if (Rules.Count == 0)
        {
            return true;
        }

        return Rules.ValidateRules() && Elements.Any(x => x.IsVisible());
    }

    public IEnumerable<FormElement> GetRuleElements()
    {
        ElementType[] allowedRuleTypes = [ElementType.Checkbox, ElementType.Date, ElementType.Number, ElementType.Radio, ElementType.Select];
        var elements = Form?.GetElements() ?? [];
        foreach (var element in elements)
        {
            var elementType = element.GetElementType();

            if (allowedRuleTypes.Contains(elementType))
            {
                yield return element;
            }
        }
    }
}
}
