using Microsoft.Data.SqlClient;
using SistemaAnalisisVentasDWLoader.Config;

namespace SistemaAnalisisVentasDWLoader.Database;

public static class SqlConnectionFactory
{
    public static SqlConnection Create()
    {
        return new SqlConnection(AppSettings.ConnectionString);
    }
}