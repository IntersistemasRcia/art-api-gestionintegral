using Microsoft.Data.SqlClient;

namespace APIArt.core.Contracts;

public interface IDataConnection
{
    SqlConnection SQL(SqlInformation? info = null);
}