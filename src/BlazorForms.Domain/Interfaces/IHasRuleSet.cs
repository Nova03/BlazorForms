namespace BlazorForms.Domain;

public interface IHasRuleSet
{
    List<Rule> Rules { get; set; }
    Form? Form { get; set; }
    RuleType RuleType { get; set; }

    IEnumerable<FormElement> GetRuleElements();
}
