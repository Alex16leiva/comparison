using Dapper;
using DataComparacion.Domain.Contratos;
using Microsoft.Data.SqlClient;

namespace DataComparacion.Infraestructure
{
    public class DapperTableComparer : ITableComparer
    {
        public async Task<int> GetCountAsync(string serverName)
        {
            string connectionsStringOriginal = "Server={0};Database=master;Trusted_Connection=True;";

            string connectionString = string.Format(connectionsStringOriginal, serverName);

            using var conn = new SqlConnection(connectionString);

            var query = $"SELECT COUNT(1) FROM table";

            return await conn.ExecuteScalarAsync<int>(query);
        }
    }
}
