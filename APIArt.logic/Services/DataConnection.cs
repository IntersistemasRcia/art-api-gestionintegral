using APIArt.core.Contracts;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace APIArt.logic.Services;

public class DataConnection(IConfiguration configuration) : IDataConnection, IDisposable
{
    private Dictionary<SqlInformation, SqlConnection>? sqlConnections;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing) return;
        var connections = sqlConnections?.Values ?? Enumerable.Empty<SqlConnection>();
        foreach (SqlConnection connection in connections) connection.Dispose();
        sqlConnections = null;
    }

    public SqlConnection SQL(SqlInformation? info = null)
    {
        info ??= SqlInformation.Default;
        sqlConnections ??= [];
        if (!sqlConnections.ContainsKey(info))
            sqlConnections.Add(info, new SqlConnection(configuration.GetConnectionString(info.Name)));
        return sqlConnections[info]!;
    }
}