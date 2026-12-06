using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        connection.Execute("""
            CREATE TABLE IF NOT EXISTS Jogos
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                NomeDoJogo TEXT NOT NULL,
                Genero TEXT NOT NULL,
                AnoLancamento INTEGER NOT NULL,
                desenvolvedora TEXT NOT NULL,
                Preco REAL NOT NULL,
                ativo INTEGER NOT NULL DEFAULT 1
            );
            """);
    }
}