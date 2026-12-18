using System.Data;
using System.Text;
using BlazorForms.Domain.Entities;
using Dapper;

namespace BlazorForms.Infrastructure.Repositories;

public class FormStatusRepository : ICreateOperation<FormStatus>, IDeleteOperation<FormStatus>, IGetOperation<FormStatus, int?>, IUpdateOperation<FormStatus>, IGetAllOperation<FormStatus>
{
    public async Task CreateAsync(FormStatus input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            $"""
            INSERT INTO form_status
            (
                name,
                description,
                requires_approval,
                is_completed,
                sort_order
            )
            VALUES
            (
                @NAME,
                @DESCRIPTION,
                @REQUIRES_APPROVAL,
                @IS_COMPLETED,
                @SORT_ORDER
            ) RETURNING status_id
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        input.StatusId = await connection.QueryFirstAsync<int>(command);
    }

    public Task DeleteAsync(FormStatus input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql = "DELETE FROM form_status WHERE status_id = @STATUS_ID";

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        return connection.ExecuteAsync(command);
    }

    public async Task<FormStatus?> GetAsync(int? statusId, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql = "SELECT * FROM form_status WHERE status_id = @STATUS_ID";

        var command = new CommandDefinition(sql, new
        {
            STATUS_ID = statusId
        }, cancellationToken: cancellationToken, transaction: transaction);

        var result = await connection.QueryFirstAsync<FormStatus>(command);

        return result;
    }

    public async Task<List<FormStatus>> GetAsync(FormStatusFilter filter, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            $"""
            SELECT * 
            FROM form_status
            WHERE 1 = 1 {GetFilterWhere(filter)}
            ORDER BY 
                sort_order ASC
            LIMIT {filter.Limit} OFFSET {(filter.PageNumber - 1) * filter.Limit}
            """;

        var command = new CommandDefinition(sql, GetFilterParameter(filter), cancellationToken: cancellationToken, transaction: transaction);

        IEnumerable<FormStatus> result = await connection.QueryAsync<FormStatus>(command);

        return result.AsList();
    }

    public Dictionary<string, object?> GetFilterParameter(FormStatusFilter filter)
    {
        return new Dictionary<string, object?>
        {
            { "SEARCH_PHRASE", $"%{filter.SearchPhrase}%" },
        };
    }

    public string GetFilterWhere(FormStatusFilter filter)
    {
        StringBuilder sb = new();
        if (!string.IsNullOrWhiteSpace(filter.SearchPhrase))
        {
            sb.AppendLine(" AND name LIKE @SEARCH_PHRASE");
        }

        string sql = sb.ToString();
        return sql;
    }

    public Task<int> GetTotalAsync(FormStatusFilter filter, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            $"""
            SELECT 
                COUNT(*) 
            FROM form_status
            WHERE 1 = 1 {GetFilterWhere(filter)}
            """;

        var command = new CommandDefinition(sql, GetFilterParameter(filter), cancellationToken: cancellationToken, transaction: transaction);

        return connection.QueryFirstAsync<int>(command);
    }

    public Task UpdateAsync(FormStatus input, IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string sql =
            """
            UPDATE form_status SET
                name = @NAME,
                description = @DESCRIPTION,
                requires_approval = @REQUIRES_APPROVAL,
                is_completed = @IS_COMPLETED,
                sort_order = @SORT_ORDER
            WHERE 
                status_id = @STATUS_ID
            """;

        var command = new CommandDefinition(sql, input.GetParameters(), cancellationToken: cancellationToken, transaction: transaction);

        return connection.QueryAsync(command);
    }

    public static async Task<IEnumerable<FormStatus>> GetAllAsync(IDbConnection connection, IDbTransaction? transaction = null, CancellationToken cancellationToken = default)
    {
        string sql = "SELECT * FROM form_status";

        var statuses = await connection.QueryAsync<FormStatus>(sql);

        return statuses;
    }

    public Task<int> GetTotalStatusAmount(IDbConnection connection)
    {
        string sql = "SELECT COUNT(*) FROM form_status";

        return connection.QueryFirstAsync<int>(sql);
    }
}
