namespace BlazorForms.Domain;

public class FormEntryTableElement : FormEntryElement
{
    public int TableRowNumber { get; set; }
    public Guid TableParentElementId { get; set; }
}
