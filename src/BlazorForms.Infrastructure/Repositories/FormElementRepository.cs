using System.Data;
using BlazorForms.Infrastructure.Extensions;
using Dapper;

namespace BlazorForms.Infrastructure.Repositories;

public class FormElementRepository : ICreateOperation<FormElement>, IDeleteOperation<FormElement>, IUpdateOperation<FormElement>
{
    private readonly RuleRepository _ruleSetService;
    private readonly CalcRuleRepository _calcRuleService;

    public FormElementRepository(RuleRepository ruleSetService, CalcRuleRepository calcRuleService)
    {
        _ruleSetService = ruleSetService;
        _calcRuleService = calcRuleService;
    }

    public async Task CreateAsync(FormElement input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            $"""
            INSERT INTO form_elements
            (
                element_id,
                form_id,
                row_id,
                column_id,
                table_parent_element_id,
                name,
                type,
                is_active,
                is_required,
                reset_on_copy,
                rule_type,
                sort_order
            )
            VALUES
            (
                @ELEMENT_ID,
                @FORM_ID,
                @ROW_ID,
                @COLUMN_ID,
                @TABLE_PARENT_ELEMENT_ID,
                @NAME,
                @TYPE,
                @IS_ACTIVE,
                @IS_REQUIRED,
                @RESET_ON_COPY,
                @RULE_TYPE,
                @SORT_ORDER
            );
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        // Custom attributes are split in the database in it's own table
        // For example form_elements_{ELEMENT}_attributes
        (string tableName, List<string> fields) = GetCustomAttributeSql(input);

        if (!string.IsNullOrWhiteSpace(tableName))
        {
            sql =
                $"""
                INSERT INTO {tableName}
                (
                    {string.Join($",{Environment.NewLine}", fields)}
                )
                VALUES
                (
                    {string.Join($",{Environment.NewLine}", fields.Select(x => $"@{x}".ToUpper()))}
                )
                """;

            command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

            await connection.ExecuteAsync(command);
        }

        if (input is FormElementWithOptions elementWithOptions)
        {
            await InsertOrUpdateFormElementsOptionsAsync(elementWithOptions, true, connection, cancellationToken: cancellationToken);
        }

        await InsertOrUpdateElementRulesAsync(input, true, connection, transaction, cancellationToken);
        await InsertOrUpdateFormTableElementsAsync(input, true, connection, transaction, cancellationToken);
        await InsertOrUpdateCalcRuleSetsAsync(input, true, connection, transaction, cancellationToken);
        await InsertOrUpdateAcceptedFileTypesAsync(input, connection, transaction, cancellationToken);
    }

    public async Task CreateOrUpdateAsync(FormElement input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            $"""
            INSERT INTO form_elements
            (
                element_id,
                form_id,
                row_id,
                column_id,
                table_parent_element_id,
                name,
                type,
                is_active,
                is_required,
                reset_on_copy,
                rule_type,
                sort_order
            )
            VALUES
            (
                @ELEMENT_ID,
                @FORM_ID,
                @ROW_ID,
                @COLUMN_ID,
                @TABLE_PARENT_ELEMENT_ID,
                @NAME,
                @TYPE,
                @IS_ACTIVE,
                @IS_REQUIRED,
                @RESET_ON_COPY,
                @RULE_TYPE,
                @SORT_ORDER
            )
            ON CONFLICT(element_id)
            DO UPDATE
            SET 
                form_id = @FORM_ID,
                row_id = @ROW_ID,
                column_id = @COLUMN_ID,
                table_parent_element_id = @TABLE_PARENT_ELEMENT_ID,
                name = @NAME,
                is_active = @IS_ACTIVE,
                is_required = @IS_REQUIRED,
                reset_on_copy = @RESET_ON_COPY,
                rule_type = @RULE_TYPE,
                sort_order = @SORT_ORDER
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        // Custom attributes are split in the database in it's own table
        // For example form_elements_{ELEMENT}_attributes
        (string tableName, List<string> fields) = GetCustomAttributeSql(input);

        if (!string.IsNullOrWhiteSpace(tableName))
        {
            sql =
                $"""
                INSERT INTO {tableName}
                (
                    {string.Join($",{Environment.NewLine}", fields)}
                )
                VALUES
                (
                    {string.Join($",{Environment.NewLine}", fields.Select(x => $"@{x}".ToUpper()))}
                )
                """;

            command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

            await connection.ExecuteAsync(command);
        }

        if (input is FormElementWithOptions elementWithOptions)
        {
            await InsertOrUpdateFormElementsOptionsAsync(elementWithOptions, false, connection, cancellationToken: cancellationToken);
        }

        await InsertOrUpdateElementRulesAsync(input, false, connection, transaction, cancellationToken);
        await InsertOrUpdateFormTableElementsAsync(input, false, connection, transaction, cancellationToken);
        await InsertOrUpdateCalcRuleSetsAsync(input, false, connection, transaction, cancellationToken);
        await InsertOrUpdateAcceptedFileTypesAsync(input, connection, transaction, cancellationToken);
    }

    private static (string tableName, List<string> fields) GetCustomAttributeSql(FormElement input)
    {
        string tableName = string.Empty;
        List<string> fields = ["element_id"];

        if (input is FormCheckboxElement)
        {
            tableName = "form_elements_checkbox_attributes";
        }

        if (input is FormDateElement)
        {
            tableName = "form_elements_date_attributes";
            fields.AddRange(["is_current_date_default", "min_value", "max_value"]);
        }

        if (input is FormFileElement)
        {
            tableName = "form_elements_file_attributes";
            fields.AddRange(["min_size", "max_size", "allow_multiple_files"]);
        }

        if (input is FormLabelElement)
        {
            tableName = "form_elements_label_attributes";
            fields.AddRange(["description", "show_on_pdf"]);
        }

        if (input is FormNumberElement)
        {
            tableName = "form_elements_number_attributes";
            fields.AddRange(["decimal_places", "min_value", "max_value", "is_summable", "default_value"]);
        }

        if (input is FormRadioElement)
        {
            tableName = "form_elements_radio_attributes";
        }

        if (input is FormSelectElement)
        {
            tableName = "form_elements_select_attributes";
        }

        if (input is FormTableElement)
        {
            tableName = "form_elements_table_attributes";
            fields.AddRange(["allow_add_rows"]);
        }

        if (input is FormTextElement)
        {
            tableName = "form_elements_text_attributes";
            fields.AddRange(["regex_pattern", "regex_validation_message", "min_length", "max_length"]);

        }

        if (input is FormTextareaElement)
        {
            tableName = "form_elements_textarea_attributes";
            fields.AddRange(["regex_pattern", "regex_validation_message", "min_length", "max_length"]);
        }

        return (tableName, fields);
    }

    public async Task DeleteAsync(FormElement input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql = "DELETE FROM form_elements WHERE element_id = @ELEMENT_ID";

        var command = new CommandDefinition(sql, input.GetParameters(), transaction: transaction, cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task UpdateAsync(FormElement input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            """
            UPDATE form_elements SET 
                form_id = @FORM_ID,
                row_id = @ROW_ID,
                column_id = @COLUMN_ID,
                table_parent_element_id = @TABLE_PARENT_ELEMENT_ID,
                name = @NAME,
                is_active = @IS_ACTIVE,
                is_required = @IS_REQUIRED,
                reset_on_copy = @RESET_ON_COPY,
                rule_type = @RULE_TYPE,
                sort_order = @SORT_ORDER
            WHERE
                element_id = @ELEMENT_ID
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        (string tableName, List<string> fields) = GetCustomAttributeSql(input);

        if (!string.IsNullOrWhiteSpace(tableName))
        {
            // Delete all rows to avoid duplicate key
            sql = $"DELETE FROM {tableName} WHERE element_id = @ELEMENT_ID";

            command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

            await connection.ExecuteAsync(command);

            sql =
                $"""
                INSERT INTO {tableName}
                (
                    {string.Join($",{Environment.NewLine}", fields)}
                )
                VALUES
                (
                    {string.Join($",{Environment.NewLine}", fields.Select(x => $"@{x}".ToUpper()))}
                )
                """;

            command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

            await connection.ExecuteAsync(command);
        }

        if (input is FormElementWithOptions elementWithOptions)
        {
            await InsertOrUpdateFormElementsOptionsAsync(elementWithOptions, false, connection, transaction, cancellationToken);

            // Delete options which are not part of the object anymore.
            if (elementWithOptions.Options.Count != 0)
            {
                List<int> optionIds = elementWithOptions.Options.Select(x => x.ElementOptionId).ToList();
                sql = $"DELETE FROM form_elements_options WHERE element_id = @ELEMENT_ID AND element_option_id NOT IN ({string.Join(",", optionIds)})";

                command = new CommandDefinition(sql, new
                {
                    ELEMENT_ID = elementWithOptions.ElementId
                }, cancellationToken: cancellationToken, transaction: transaction);

                await connection.ExecuteAsync(command);
            }
            else
            {
                sql = "DELETE FROM form_elements_options WHERE element_id = @ELEMENT_ID";

                command = new CommandDefinition(sql, new
                {
                    ELEMENT_ID = elementWithOptions.ElementId
                }, cancellationToken: cancellationToken, transaction: transaction);

                await connection.ExecuteAsync(command);
            }
        }

        await InsertOrUpdateElementRulesAsync(input, false, connection, transaction, cancellationToken);
        await InsertOrUpdateFormTableElementsAsync(input, false, connection, transaction, cancellationToken);
        await InsertOrUpdateCalcRuleSetsAsync(input, false, connection, transaction, cancellationToken);
        await InsertOrUpdateAcceptedFileTypesAsync(input, connection, transaction, cancellationToken);
    }
    private async Task InsertOrUpdateAcceptedFileTypesAsync(FormElement input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (input is FormFileElement fileElement)
        {
            string sql = "DELETE FROM form_elements_file_types WHERE element_id = @ELEMENT_ID";

            var command = new CommandDefinition(sql, new
            {
                ELEMENT_ID = input.ElementId
            }, cancellationToken: cancellationToken, transaction: transaction);

            await connection.ExecuteAsync(command);

            foreach (var contentType in fileElement.AcceptedFileTypes)
            {
                sql =
                    """
                    INSERT INTO form_elements_file_types
                    (
                        element_id,
                        content_type
                    )
                    VALUES
                    (
                        @ELEMENT_ID,
                        @CONTENT_TYPE
                    )
                    """;

                command = new CommandDefinition(sql, new
                {
                    ELEMENT_ID = input.ElementId,
                    CONTENT_TYPE = contentType
                }, cancellationToken: cancellationToken, transaction: transaction);

                await connection.ExecuteAsync(command);
            }
        }
    }
    private async Task InsertOrUpdateElementRulesAsync(FormElement input, bool forceCreate, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Rules.SetSortOrder();
        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            rule.ColumnId = input.ColumnId;
            rule.ElementId = input.ElementId;
            if (rule.RuleId is 0 || forceCreate)
            {
                await _ruleSetService.CreateAsync(rule, connection, transaction, cancellationToken);
            }
            else
            {
                await _ruleSetService.UpdateAsync(rule, connection, transaction, cancellationToken);
            }
        }
    }

    private async Task InsertOrUpdateFormElementsOptionsAsync(FormElementWithOptions input, bool forceCreate, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        foreach (var option in input.Options)
        {
            option.ElementId = input.ElementId;
            string sql;
            if (option.ElementOptionId is 0 || forceCreate)
            {
                sql =
                    $"""
                    INSERT INTO form_elements_options
                    (
                        element_id,
                        name
                    )
                    VALUES
                    (
                        @ELEMENT_ID,
                        @NAME
                    )
                    RETURNING element_option_id;
                    """;

                var command = new CommandDefinition(sql, option.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

                option.ElementOptionId = await connection.QueryFirstAsync<int>(command);

            }
            else
            {
                sql =
                    """
                    UPDATE form_elements_options SET
                        element_id = @ELEMENT_ID,
                        name = @NAME
                    WHERE
                        element_option_id = @ELEMENT_OPTION_ID
                    """;

                var command = new CommandDefinition(sql, option.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

                await connection.ExecuteAsync(command);
            }
        }

    }
    private async Task InsertOrUpdateFormTableElementsAsync(FormElement input, bool forceCreate, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (input is FormTableElement tableElement)
        {
            tableElement.Elements.SetSortOrder();
            foreach (var table_element in tableElement.Elements)
            {
                table_element.FormId = input.FormId;
                table_element.RowId = input.RowId;
                table_element.ColumnId = input.ColumnId;
                table_element.TableParentElementId = input.ElementId;
                if (forceCreate)
                {
                    await CreateAsync(table_element, connection, transaction, cancellationToken);
                }
                else
                {
                    await CreateOrUpdateAsync(table_element, connection, transaction, cancellationToken);
                }
            }
        }
    }
    private async Task InsertOrUpdateCalcRuleSetsAsync(FormElement input, bool forceCreate, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (input is FormNumberElement formNumberElement)
        {
            formNumberElement.CalcRules.SetSortOrder();
            foreach (var calcRule in formNumberElement.CalcRules)
            {
                calcRule.ElementId = input.ElementId;
                if (calcRule.CalcRuleId is 0 || forceCreate)
                {
                    await _calcRuleService.CreateAsync(calcRule, connection, transaction, cancellationToken);
                }
                else
                {
                    await _calcRuleService.UpdateAsync(calcRule, connection, transaction, cancellationToken);
                }
            }
        }
    }
}
