using System.Text.Json.Serialization;

namespace BlazorForms.Domain;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FormCheckboxElement), "checkbox")]
[JsonDerivedType(typeof(FormDateElement), "date")]
[JsonDerivedType(typeof(FormFileElement), "file")]
[JsonDerivedType(typeof(FormLabelElement), "label")]
[JsonDerivedType(typeof(FormNumberElement), "number")]
[JsonDerivedType(typeof(FormRadioElement), "radio")]
[JsonDerivedType(typeof(FormSelectElement), "select")]
[JsonDerivedType(typeof(FormTableElement), "table")]
[JsonDerivedType(typeof(FormTextareaElement), "textarea")]
[JsonDerivedType(typeof(FormTextElement), "text")]
public abstract class FormElement : IDbModel<Guid>, IHasSortableElement, IHasRuleSet, IHasTabs<FormElementTabs>, ICloneable
{
    public Guid ElementId { get; set; }
    public Guid FormId { get; set; }
    public Guid RowId { get; set; }
    public Guid ColumnId { get; set; }
    public Guid? TableParentElementId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool IsRequired { get; set; }
    public bool ResetOnCopy { get; set; }
    public RuleType RuleType { get; set; }
    public int SortOrder { get; set; }
    public int EntryId { get; set; }
    public Guid GetIdentifier() => ElementId;
    public override string ToString() => Name;
    public abstract ElementType GetElementType();
    [JsonIgnore]
    public FormColumn? Parent { get; set; }
    public List<Rule> Rules { get; set; } = [];
    [JsonIgnore]
    public FormRow? Row => Parent?.Parent;
    [JsonIgnore]
    public Form? Form { get; set; }

    public virtual Dictionary<string, object?> GetParameters()
    {
        return new Dictionary<string, object?>
            {
                { "ELEMENT_ID", ElementId },
                { "FORM_ID", FormId },
                { "ROW_ID", RowId },
                { "COLUMN_ID", ColumnId },
                { "NAME", Name },
                { "IS_ACTIVE", IsActive },
                { "IS_REQUIRED", IsRequired },
                { "RESET_ON_COPY", ResetOnCopy },
                { "SORT_ORDER", SortOrder },
                { "TYPE", GetElementType().ToString() },
                { "TABLE_PARENT_ELEMENT_ID", TableParentElementId },
                { "RULE_TYPE", RuleType.ToString() },
                { "ENTRY_ID", EntryId },
                { "VALUE_STRING", string.Empty },
                { "VALUE_BOOLEAN", false },
                { "VALUE_NUMBER", 0 },
                { "VALUE_DATE", null },
            };
    }

    public Guid? GuidTableCount { get; set; }
    public FormElement()
    {
        GenerateGuid();
    }

    public void GenerateGuid()
    {
        ElementId = Guid.NewGuid();
    }
    public abstract string GetDefaultName();
    public FormElementTabs ActiveTab { get; set; }


    public abstract void SetValue(FormEntryElement element);
    public abstract void Reset();

    public IEnumerable<FormElement> GetRuleElements()
    {
        ElementType[] allowedRuleTypes = [ElementType.Checkbox, ElementType.Date, ElementType.Number, ElementType.Radio, ElementType.Select];
        var elements = Form?.GetElements() ?? [];
        foreach (var element in elements)
        {
            if (element == this)
            {
                continue;
            }

            var elementType = element.GetElementType();

            if (elementType is ElementType.Table && element is FormTableElement formTableElement)
            {
                foreach (var tableElement in formTableElement.Elements)
                {
                    if (tableElement == this)
                    {
                        continue;
                    }

                    if (allowedRuleTypes.Contains(tableElement.GetElementType()))
                    {
                        yield return tableElement;
                    }
                }
            }
            else if (allowedRuleTypes.Contains(elementType))
            {
                yield return element;
            }
        }
    }

    public abstract object Clone();
}
