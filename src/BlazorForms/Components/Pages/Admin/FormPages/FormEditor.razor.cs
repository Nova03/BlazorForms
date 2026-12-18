using BlazorForms.Domain;
using BlazorForms.Domain.Enums;
using BlazorForms.Infrastructure.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.FluentUI.AspNetCore.Components;
using BlazorForms.Infrastructure;

namespace BlazorForms.Components.Pages.Admin.FormPages;

public partial class FormEditor
{
    [Inject]
    public IValidator<Form> Validator { get; set; } = default!;
    private bool _isDragging;
    private bool _isToolbarDrag;
    private bool _editFormProperties = false;
    private DragType _dragType;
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

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();

        StartCopy?.InitCopy();

        if (EditMode == EditMode.Create)
        {
            _editFormProperties = true;
        }
    }

    private void OnRowDropEnd(FluentDragEventArgs<FormRow> e)
    {
        if (e.Target.Data is not null && (e.Target.Data as string) == "DeleteZone")
        {
            return;
        }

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
        if (e.Target.Data is not null && (e.Target.Data as string) == "DeleteZone")
        {
            return;
        }

        var fromToolbar = ReferenceEquals(e.Source.Item, _toolbarColumn);

        FormColumn? insertColumn;

        if (fromToolbar)
        {
            insertColumn = new();
        }
        else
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
            if (!fromToolbar)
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
        if (e.Target.Data is not null && (e.Target.Data as string) == "DeleteZone")
        {
            return;
        }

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

    public void DropDelete<T>(FluentDragEventArgs<T> e)
    {
        if (Input is null)
        {
            return;
        }

        var deleteItem = e.Source.Item;

        if (deleteItem is FormRow deleteRow)
        {
            Input.RemoveRow(deleteRow);
        }

        if (deleteItem is FormColumn deleteColumn)
        {
            Input.RemoveColumn(deleteColumn);
            Input.RemoveEmptyRows();
        }

        if (deleteItem is FormElement deleteElement)
        {
            Input.RemoveElement(deleteElement);
        }
    }

    public void DeleteRulesForElement(params FormElement[] elements)
    {
        foreach (var row in Input.Rows)
        {
            row.Rules.RemoveAll(x => elements.Contains(x.Element));
            foreach (var column in row.Columns)
            {
                column.Rules.RemoveAll(x => elements.Contains(x.Element));
                foreach (var element in column.Elements)
                {
                    element.Rules.RemoveAll(x => elements.Contains(x.Element));

                    if (element is FormTableElement formTableElement)
                    {
                        foreach (var table_element in formTableElement.Elements)
                        {
                            table_element.Rules.RemoveAll(x => elements.Contains(x.Element));
                        }
                    }

                    if (element is FormNumberElement numberElement)
                    {
                        numberElement.CalcRules.RemoveAll(x => elements.Select(x => x.ElementId).Contains(x.GuidElement));
                    }
                }
            }
        }
    }

    private void OnDragStart<T>(FluentDragEventArgs<T> e)
    {
        _isDragging = true;
        _dragType = e.Source.Item switch
        {
            FormRow => DragType.Row,
            FormColumn => DragType.Column,
            FormElement => DragType.Element,
            _ => DragType.None
        };
    }

    private void OnDragEnd<T>(FluentDragEventArgs<T> e)
    {
        _isDragging = false;
        _isToolbarDrag = false;
    }

    private void OnToolbarDragStart<T>(FluentDragEventArgs<T> e)
    {
        _isToolbarDrag = true;
    }

    private void OnToolbarDragEnd<T>(FluentDragEventArgs<T> e)
    {
        _isToolbarDrag = false;
    }

    private void CloseItemAsync()
    {
        throw new NotImplementedException();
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
