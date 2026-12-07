using System.Data;
using BlazorForms.Domain;
using Dapper;

namespace BlazorForms.Infrastructure.Repositories;

public class CalcRuleRepository : ICreateOperation<CalcRule>, IUpdateOperation<CalcRule>
{
    public async Task CreateAsync(CalcRule input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            $"""
            INSERT INTO form_elements_number_calc_rules 
            (
                element_id,
                math_operator,
                guid_element,
                sort_order
            )
            VALUES
            (
                @ELEMENT_ID,
                @MATH_OPERATOR,
                @GUID_ELEMENT,
                @SORT_ORDER
            )
            RETURNING calc_rule_id;
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        input.CalcRuleId = await connection.QueryFirstAsync<int>(command);
    }

    public async Task UpdateAsync(CalcRule input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            """
            UPDATE form_elements_number_calc_rules SET
                math_operator = @MATH_OPERATOR,
                guid_element = @GUID_ELEMENT,
                sort_order = @SORT_ORDER
            WHERE 
                calc_rule_id = @CALC_RULE_ID
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        await connection.ExecuteAsync(command);
    }
}
