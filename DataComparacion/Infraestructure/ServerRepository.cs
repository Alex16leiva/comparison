using Dapper;
using DataComparacion.Domain.Contratos;
using DataComparacion.Domain.Entidad;
using Microsoft.Data.SqlClient;

namespace DataComparacion.Infraestructure
{
    public class ServerRepository : IServerRepository
    {
        private readonly string _configConnection;

        public ServerRepository(IConfiguration config)
        {
            _configConnection = config.GetConnectionString("ConfigDb");
        }

        public async Task<List<Terminal>> GetAllAsync()
        {
            using var conn = new SqlConnection(_configConnection);

            var sql = @"SELECT Name, ConnectionString FROM Servers";

            var result = await conn.QueryAsync<Terminal>(sql);

            return result.ToList();
        }
    }
}
