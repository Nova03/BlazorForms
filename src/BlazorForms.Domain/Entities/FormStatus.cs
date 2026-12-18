namespace BlazorForms.Domain.Entities;

public class FormStatus : IDbModel<int?>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public bool RequiresApproval { get; set; }
    public bool IsCompleted { get; set; }
    public int SortOrder { get; set; }
    public int? GetIdentifier()
    {
        return StatusId > 0 ? StatusId : null;
    }

    public Dictionary<string, object?> GetParameters()
    {
        return new Dictionary<string, object?>
        {
            { "NAME", Name },
            { "DESCRIPTION", Description},
            { "STATUS_ID", StatusId },
            { "REQUIRES_APPROVAL", RequiresApproval },
            { "IS_COMPLETED", IsCompleted },
            { "SORT_ORDER", SortOrder }
        };
    }
}

public class FormStatusDescription
{
    public int StatusId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
