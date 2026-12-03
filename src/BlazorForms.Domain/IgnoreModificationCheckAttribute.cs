namespace BlazorForms.Domain;

[AttributeUsage(AttributeTargets.Property)]
public sealed class IgnoreModificationCheckAttribute : Attribute
{
}
