using System.Data;
using BlazorForms.Infrastructure.Extensions;
using Dapper;

namespace BlazorForms.Infrastructure.Repositories;

public class FormColumnRepository : ICreateOperation<FormColumn>, IDeleteOperation<FormColumn>, IUpdateOperation<FormColumn>
{
    private readonly FormElementRepository _formElementService;
    private readonly RuleRepository _ruleService;

    public FormColumnRepository(FormElementRepository formElementService, RuleRepository ruleService)
    {
        _formElementService = formElementService;
        _ruleService = ruleService;
    }

    public async Task CreateAsync(FormColumn input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Elements.SetSortOrder();
        string sql =
            $"""
            INSERT INTO form_columns 
            (
                column_id,
                form_id,
                row_id,
                is_active,
                rule_type,
                sort_order
            )
            VALUES
            (
                @COLUMN_ID,
                @FORM_ID,
                @ROW_ID,
                @IS_ACTIVE,
                @RULE_TYPE,
                @SORT_ORDER
            );
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        foreach (var element in input.Elements)
        {
            element.FormId = input.FormId;
            element.RowId = input.RowId;
            element.ColumnId = input.ColumnId;
            await _formElementService.CreateOrUpdateAsync(element, connection, cancellationToken: cancellationToken);
        }

        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            rule.ColumnId = input.ColumnId;
            if (rule.RuleId is 0)
            {
                await _ruleService.CreateAsync(rule, connection, cancellationToken: cancellationToken);
            }
            else
            {
                await _ruleService.UpdateAsync(rule, connection, cancellationToken: cancellationToken);
            }
        }
    }

    public async Task CreateOrUpdateAsync(FormColumn input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Elements.SetSortOrder();
        string sql =
            $"""
            INSERT INTO form_columns 
            (
                column_id,
                form_id,
                row_id,
                is_active,
                rule_type,
                sort_order
            )
            VALUES
            (
                @COLUMN_ID,
                @FORM_ID,
                @ROW_ID,
                @IS_ACTIVE,
                @RULE_TYPE,
                @SORT_ORDER
            )
            ON CONFLICT(column_id)
            DO UPDATE
            SET
                form_id = @FORM_ID,
                row_id = @ROW_ID,
                is_active = @IS_ACTIVE,
                rule_type = @RULE_TYPE,
                sort_order = @SORT_ORDER
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        foreach (var element in input.Elements)
        {
            element.FormId = input.FormId;
            element.RowId = input.RowId;
            element.ColumnId = input.ColumnId;
            await _formElementService.CreateOrUpdateAsync(element, connection, cancellationToken: cancellationToken);
        }

        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            rule.ColumnId = input.ColumnId;
            if (rule.RuleId is 0)
            {
                await _ruleService.CreateAsync(rule, connection, cancellationToken: cancellationToken);
            }
            else
            {
                await _ruleService.UpdateAsync(rule, connection, cancellationToken: cancellationToken);
            }
        }
    }

    public async Task DeleteAsync(FormColumn input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql = "DELETE FROM form_columns WHERE column_id = @COLUMN_ID";

        var command = new CommandDefinition(sql, new
        {
            COLUMN_ID = input.ColumnId
        }, cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);
    }

    public async Task UpdateAsync(FormColumn input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Elements.SetSortOrder();
        string sql =
            """
            UPDATE form_columns SET
                form_id = @FORM_ID,
                row_id = @ROW_ID,
                is_active = @IS_ACTIVE,
                rule_type = @RULE_TYPE,
                sort_order = @SORT_ORDER
            WHERE
                column_id = @COLUMN_ID
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        foreach (var element in input.Elements)
        {
            element.FormId = input.FormId;
            element.RowId = input.RowId;
            element.ColumnId = input.ColumnId;
            await _formElementService.CreateOrUpdateAsync(element, connection, cancellationToken: cancellationToken);
        }

        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            rule.ColumnId = input.ColumnId;
            if (rule.RuleId is 0)
            {
                await _ruleService.CreateAsync(rule, connection, cancellationToken: cancellationToken);
            }
            else
            {
                await _ruleService.UpdateAsync(rule, connection, cancellationToken: cancellationToken);
            }
        }
    }
}
