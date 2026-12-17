using Microsoft.Data.SqlClient;

namespace MesWEB.Data;

internal static class SqlServerConnectionStringFactory
{
    public static string Create(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        var builder = new SqlConnectionStringBuilder(connectionString ?? string.Empty);

        var server = configuration["Database:Server"];
        var port = configuration["Database:Port"];
        if (!string.IsNullOrWhiteSpace(server) || !string.IsNullOrWhiteSpace(port))
        {
            var dataSource = string.IsNullOrWhiteSpace(server) ? builder.DataSource : server;
            if (string.IsNullOrWhiteSpace(dataSource))
            {
                throw new InvalidOperationException("Database:Port を指定する場合は Database:Server も指定してください。");
            }

            if (!string.IsNullOrWhiteSpace(port))
            {
                if (!int.TryParse(port, out var portNumber) || portNumber is < 1 or > 65535)
                {
                    throw new InvalidOperationException("Database:Port は 1 から 65535 の数値で指定してください。");
                }

                var commaIndex = dataSource.IndexOf(',');
                if (commaIndex >= 0)
                {
                    dataSource = dataSource[..commaIndex];
                }

                dataSource = $"{dataSource},{portNumber}";
            }

            builder.DataSource = dataSource;
        }

        SetIfConfigured(configuration, "Database:Name", value => builder.InitialCatalog = value);
        SetIfConfigured(configuration, "Database:UserId", value => builder.UserID = value);
        SetIfConfigured(configuration, "Database:Password", value => builder.Password = value);
        SetIfConfigured(configuration, "Database:Encrypt", value => builder.Encrypt = ParseBoolean("Database:Encrypt", value));
        SetIfConfigured(configuration, "Database:TrustServerCertificate", value => builder.TrustServerCertificate = ParseBoolean("Database:TrustServerCertificate", value));
        SetIfConfigured(configuration, "Database:MultipleActiveResultSets", value => builder.MultipleActiveResultSets = ParseBoolean("Database:MultipleActiveResultSets", value));
        SetIfConfigured(configuration, "Database:ConnectionTimeout", value => builder.ConnectTimeout = ParseTimeout(value));

        if (string.IsNullOrWhiteSpace(builder.DataSource) || string.IsNullOrWhiteSpace(builder.InitialCatalog))
        {
            throw new InvalidOperationException("SQL Server の接続先を設定してください。Database:Server と Database:Name、または ConnectionStrings:Default を指定してください。");
        }

        return builder.ConnectionString;
    }

    private static void SetIfConfigured(IConfiguration configuration, string key, Action<string> setter)
    {
        var value = configuration[key];
        if (value is not null)
        {
            setter(value);
        }
    }

    private static bool ParseBoolean(string key, string value)
    {
        if (bool.TryParse(value, out var result))
        {
            return result;
        }

        throw new InvalidOperationException($"{key} は true または false で指定してください。");
    }

    private static int ParseTimeout(string value)
    {
        if (int.TryParse(value, out var result) && result >= 0)
        {
            return result;
        }

        throw new InvalidOperationException("Database:ConnectionTimeout は 0 以上の数値で指定してください。");
    }
}
