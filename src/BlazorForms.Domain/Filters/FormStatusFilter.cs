namespace BlazorForms.Domain;

public record FormStatusFilter : PageFilterBase
{
    public override FilterTypes FilterType => FilterTypes.FormStatus;
}
