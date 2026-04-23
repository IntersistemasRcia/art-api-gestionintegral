using Microsoft.Data.SqlClient;

namespace core.Contracts;

public interface IDataConnection
{
    SqlConnection SQL(SqlInformation? info = null);
}