namespace BlazorForms.Domain;

public class FormEntryElement
{
    public int EntryId { get; set; }
    public Guid FormId { get; set; }
    public Guid ElementId { get; set; }
    public bool ValueBoolean { get; set; }
    public string ValueString { get; set; } = string.Empty;
    public decimal ValueNumber { get; set; }
    public DateTime ValueDate { get; set; }
}
