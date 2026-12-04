using System.Data;
using BlazorForms.Domain;
using BlazorForms.Extensions;
using Dapper;

namespace BlazorForms.Services;

public class FormRowService : ICreateOperation<FormRow>, IUpdateOperation<FormRow>, IDeleteOperation<FormRow>
{
    private readonly FormColumnService _formColumnService;
    private readonly RuleService _ruleService;

    public FormRowService(FormColumnService formColumnService, RuleService ruleService)
    {
        _formColumnService = formColumnService;
        _ruleService = ruleService;
    }
    public async Task CreateAsync(FormRow input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Columns.SetSortOrder();
        string sql =
            $"""
            INSERT INTO form_rows
            (
                row_id,
                form_id,
                is_active,
                rule_type,
                sort_order
            )
            VALUES
            (
                @ROW_ID,
                @FORM_ID,
                @IS_ACTIVE,
                @RULE_TYPE,
                @SORT_ORDER
            );
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        foreach (var column in input.Columns)
        {
            column.FormId = input.FormId;
            column.RowId = input.RowId;
            await _formColumnService.CreateOrUpdateAsync(column, connection, transaction, cancellationToken);
        }

        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            await _ruleService.CreateAsync(rule, connection, cancellationToken: cancellationToken);
        }
    }

    public async Task CreateOrUpdateAsync(FormRow input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Columns.SetSortOrder();
        string sql =
            $"""
            INSERT INTO form_rows
            (
                row_id,
                form_id,
                is_active,
                rule_type,
                sort_order
            )
            VALUES
            (
                @ROW_ID,
                @FORM_ID,
                @IS_ACTIVE,
                @RULE_TYPE,
                @SORT_ORDER
            )
            ON CONFLICT (user_id)
            DO UPDATE
            SET
                form_id = @FORM_ID,
                is_active = @IS_ACTIVE,
                rule_type = @RULE_TYPE,
                SORT_ORDER = @SORT_ORDER
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        foreach (var column in input.Columns)
        {
            column.FormId = input.FormId;
            column.RowId = input.RowId;
            await _formColumnService.CreateOrUpdateAsync(column, connection, transaction, cancellationToken);
        }

        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            await _ruleService.CreateAsync(rule, connection, cancellationToken: cancellationToken);
        }
    }

    public async Task DeleteAsync(FormRow input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql = "DELETE FROM form_rows WHERE row_id = @ROW_ID";

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);
    }

    public async Task UpdateAsync(FormRow input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        input.Columns.SetSortOrder();
        string sql =
            """
            UPDATE form_rows SET
                form_id = @FORM_ID,
                is_active = @IS_ACTIVE,
                rule_type = @RULE_TYPE,
                SORT_ORDER = @SORT_ORDER
            WHERE
                row_id = @ROW_ID
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);

        foreach (var column in input.Columns)
        {
            column.FormId = input.FormId;
            column.RowId = input.RowId;
            await _formColumnService.CreateOrUpdateAsync(column, connection, transaction, cancellationToken);
        }

        foreach (var rule in input.Rules)
        {
            rule.FormId = input.FormId;
            rule.RowId = input.RowId;
            if (rule.RuleId is 0)
            {
                await _ruleService.CreateAsync(rule, connection, transaction, cancellationToken);
            }
            else
            {
                await _ruleService.UpdateAsync(rule, connection, transaction, cancellationToken);
            }
        }
    }
}
