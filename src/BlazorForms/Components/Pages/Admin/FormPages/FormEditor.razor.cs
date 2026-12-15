using System.Text;
using BlazorForms.Domain;
using BlazorForms.Infrastructure.Extensions;
using FluentValidation.Results;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.FluentUI.AspNetCore.Components;

namespace BlazorForms.Components.Pages.Admin.FormPages;

public partial class FormEditor
{
    private bool _editFormProperties { get; set; }
    private readonly FormRow _toolbarRow = new();
    private readonly FormColumn _toolbarColumn = new();
    private readonly FormCheckboxElement _toolbarCheckBox = new();
    private FluentDragGroup<FormRow> _rowGroup = new();
    private FluentDragGroup<FormColumn> _columnGroup = new();
    private FluentDragGroup<FormElement> _formElementGroup = new();
    private List<FormElement> _toolbarElements =
        [
            new FormTextElement() { Name = "Text" },
            new FormTextareaElement() { Name = "Textarea" },
            new FormLabelElement() { Name = "Label" },
            new FormNumberElement() { Name = "Number" },
            new FormCheckboxElement() { Name = "Checkbox" },
            new FormDateElement() { Name = "Date" },
            new FormSelectElement() { Name = "Select" },
            new FormRadioElement() { Name = "Radio" },
            new FormTableElement() { Name = "Table" },
            new FormFileElement() { Name = "File" }
        ];

    private void OnRowDropEnd(FluentDragEventArgs<FormRow> e)
    {
        var fromToolbar = ReferenceEquals(e.Source.Item, _toolbarRow);

        FormRow? insertRow;

        if (fromToolbar)
        {
            insertRow = new();
        }
        else
        {
            insertRow = e.Source.Item;
        }

        var target = e.Target.Item;
        int targetIndex = Input.Rows.IndexOf(target);

        Input.Rows.Remove(insertRow);
        Input.Rows.Insert(targetIndex, insertRow);
    }

    private void OnColumnDropEnd(FluentDragEventArgs<FormColumn> e)
    {
        var fromToolbar = ReferenceEquals(e.Source.Item, _toolbarColumn);

        FormColumn? insertColumn;

        if (fromToolbar)
        {
            insertColumn = new();
        } else
        {
            insertColumn = e.Source.Item;
        }

        var sourceRow = e.Source.Data as FormRow;
        var targetRow = e.Target.Data as FormRow;

        if ((sourceRow is null && !fromToolbar) || targetRow is null)
        {
            return;
        }

        var target = e.Target.Item;
        int targetIndex = targetRow.Columns.IndexOf(target);

        if (sourceRow == targetRow)
        {
            sourceRow.Columns.Remove(insertColumn);
            sourceRow.Columns.Insert(targetIndex, insertColumn);
        }
        else
        {
            if(!fromToolbar)
            {
                sourceRow.Columns.Remove(insertColumn);
            }

            if (targetIndex != -1)
            {
                targetRow.Columns.Insert(targetIndex, insertColumn);
            }
            else
            {
                targetRow.Columns.Add(insertColumn);
            }
        }
    }

    private void OnDropElement(FluentDragEventArgs<FormElement> e)
    {
        var sourceColumn = e.Source.Data as FormColumn;
        var targetColumn = e.Target.Data as FormColumn;

        var isToolBarElement = _toolbarElements.Any(x => ReferenceEquals(x, e.Source.Item));

        if ((sourceColumn is null && !isToolBarElement) || targetColumn is null)
        {
            return;
        }

        var source = e.Source.Item;
        var target = e.Target.Item;
        int targetIndex = targetColumn.Elements.IndexOf(target);

        if (sourceColumn == targetColumn)
        {
            sourceColumn.Elements.Remove(source);
            sourceColumn.Elements.Insert(targetIndex, source);
        }
        else
        {
            if (!isToolBarElement)
            {
                sourceColumn.Elements.Remove(source);
            }

            if (targetIndex != -1)
            {
                targetColumn.Elements.Insert(targetIndex, source);
            }
            else
            {
                targetColumn.Elements.Add(source);
            }
        }
    }

    private void CloseItemAsync()
    {
        throw new NotImplementedException();
    }

    private async Task SaveAsync()
    {
        if (Input is null)
        {
            return;
        }

        ValidationResult validationResult = Validator.Validate(Input);

        if(!validationResult.IsValid)
        {
            var errorBuilder = new StringBuilder();

            foreach(var item in validationResult.Errors)
            {
                errorBuilder.AppendLine(Environment.NewLine);
                errorBuilder.AppendLine(item.ErrorMessage);
            }

            string errorMessage = errorBuilder.ToString();

            await NotificationService.ShowErrorToastAsync(title: "Speichern nicht möglich, da die Validierung des Formulars fehlgeschlagen ist.", errorMessage);
        }
    }

    private async Task OnBeforeInternalNavigation(LocationChangingContext context)
    {
        if (Input.HasBeenModified(StartCopy))
        {
            var result = await DialogService.ShowConfirmationAsync(message: "Sie haben noch nicht alle Änderungen gespeichert. Möchten Sie den Editor dennoch verlassen?", title: "Ungespeicherte Änderungen verwerfen?", primaryButton: "Seite verlassen", secondaryButton: "Abbrechen");

            if (result.Cancelled)
            {
                context.PreventNavigation();
            }
        }
    }
}
