using System.Data;
using Microsoft.Data.Sqlite;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace PromptApi.Data
{
    public class PromptRepository
    {
        private readonly string _connectionString;

        public PromptRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection CreateConnection() =>
            new SqliteConnection(_connectionString);

        public async Task TestConnectionAsync()
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();
            Console.WriteLine("Conexão com o banco estabelecida com sucesso!");
        }
    }
}
