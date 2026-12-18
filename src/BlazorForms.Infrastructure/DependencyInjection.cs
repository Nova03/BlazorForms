using BlazorForms.Infrastructure.Auth;
using BlazorForms.Infrastructure.Database;
using BlazorForms.Infrastructure.Repositories;
using Dapper;
using HSTrend.Core.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorForms.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration config)
    {
        // Configure dapper
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddScoped<UserRepository>();

        services.AddScoped<LoginService>();
        services.AddScoped<LdapProvider>();
        services.AddScoped<AuthService>();
        services.AddScoped<RedirectManager>();
        services.AddScoped<CalcRuleRepository>();
        services.AddScoped<FormColumnRepository>();
        services.AddScoped<FormElementRepository>();
        services.AddScoped<FormRepository>();
        services.AddScoped<FormRowRepository>();
        services.AddScoped<RuleRepository>();

        // Options
        services.AddOptions<LdapOptions>()
            .Bind(config.GetRequiredSection(LdapOptions.SectionName));

        StorageExtensions.RegisterProvider(async (connection) =>
        {
            Storage.AddToStorage(await FormStatusRepository.GetAllAsync(connection));
        };


        return services;
    }
    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));
        services.AddSingleton(_ => new DbInitializer(connectionString));
        return services;
    }
}
