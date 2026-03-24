using Dapper;
using Npgsql;
using RAG.Api.Models;

namespace RAG.Api.Data
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Connection string não encontrada.");
        }

        public async Task SalvarDocumentoAsync(string texto, float[] embedding)
        {
            const string sql = @"
            INSERT INTO documentos (conteudo, embedding)
            VALUES (@Texto, @Embedding);
               ";

            await using var connection = new NpgsqlConnection(_connectionString);

            await connection.ExecuteAsync(sql, new
            {
                Texto = texto,
                Embedding = embedding
            });
        }

        public async Task<List<Documento>> BuscarSimilaresAsync(float[] embedding)
        {
                    const string sql = @"
                SELECT conteudo AS Conteudo
                FROM documentos
                ORDER BY embedding <-> @Vector::vector
                LIMIT 5;
            ";

            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var resultados = await connection.QueryAsync<Documento>(
                sql,
                new { Vector = embedding }
            );

            return resultados.ToList();
        }
    }
}
