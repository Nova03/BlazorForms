using System.Data;
using BlazorForms.Infrastructure.Database;
using Microsoft.Extensions.Configuration;

namespace HSTrend.Core.Extensions;

public static class StorageExtensions
{
    private static List<Func<IDbConnection, Task>> Provider { get; } = [];

    public static void RegisterProvider(Func<IDbConnection, Task> provider)
    {
        Provider.Add(provider);
    }

    public static async Task RegisterHSTrendStorageAsync(IConfiguration configuration, IDbConnectionFactory _dbConnectionfactory)
    {
        using var connection = await _dbConnectionfactory.CreateConnectionAsync();

        foreach (var configure in Provider)
        {
            await configure(connection);
        }
    }
}
