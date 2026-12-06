using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories
{
    public class JogoRepository : IJogoRepository
    {
        private readonly DbContext _context;

        public JogoRepository(DbContext context)
        {
            _context = context;
        }

        public List<Jogo> ObterTodos()
        {
            const string sql = """
                SELECT
                    Id,
                    NomeDoJogo,
                    Genero,
                    AnoLancamento,
                    desenvolvedora,
                    Preco,
                    ativo
                FROM Jogos
                ORDER BY Id
                """;

            using var connection = _context.CreateConnection();

            return connection.Query<Jogo>(sql).ToList();
        }

        public Jogo ObterPorId(int id)
        {
            const string sql = """
                SELECT
                    Id,
                    NomeDoJogo,
                    Genero,
                    AnoLancamento,
                    desenvolvedora,
                    Preco,
                    ativo
                FROM Jogos
                WHERE Id = @Id
                """;

            using var connection = _context.CreateConnection();

            return connection.QueryFirstOrDefault<Jogo>(
                sql,
                new { Id = id }
            ) ?? throw new KeyNotFoundException(
                $"Jogo com o Id {id} não encontrado.");
        }

        public void AdicionarJogo(Jogo jogo)
        {
            ArgumentNullException.ThrowIfNull(jogo);

            const string sql = """
                INSERT INTO Jogos
                (
                    NomeDoJogo,
                    Genero,
                    AnoLancamento,
                    desenvolvedora,
                    Preco,
                    ativo
                )
                VALUES
                (
                    @NomeDoJogo,
                    @Genero,
                    @AnoLancamento,
                    @desenvolvedora,
                    @Preco,
                    @ativo
                )
                """;

            using var connection = _context.CreateConnection();

            connection.Execute(sql, jogo);
        }

        public void AtualizarJogo(Jogo jogo)
        {
            ArgumentNullException.ThrowIfNull(jogo);

            const string sql = """
                UPDATE Jogos
                SET
                    NomeDoJogo = @NomeDoJogo,
                    Genero = @Genero,
                    AnoLancamento = @AnoLancamento,
                    desenvolvedora = @desenvolvedora,
                    Preco = @Preco,
                    ativo = @ativo
                WHERE Id = @Id
                """;

            using var connection = _context.CreateConnection();

            connection.Execute(sql, jogo);
        }

        public void ExcluirJogo(int id)
        {
            // Exclusão lógica: apenas desativa o jogo.
            const string sql = """
                UPDATE Jogos
                SET ativo = 0
                WHERE Id = @Id
                """;

            using var connection = _context.CreateConnection();

            connection.Execute(sql, new { Id = id });
        }

        public List<Jogo> ConsultarPorGenero(string genero)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(genero);

            const string sql = """
                SELECT
                    Id,
                    NomeDoJogo,
                    Genero,
                    AnoLancamento,
                    desenvolvedora,
                    Preco,
                    ativo
                FROM Jogos
                WHERE Genero like '%@Genero%'
                ORDER BY NomeDoJogo
                """;

            using var connection = _context.CreateConnection();

            return connection.Query<Jogo>(
                sql,
                new { Genero = genero }
            ).ToList();
        }

        public List<Jogo> ListarAtivos()
        {
            const string sql = """
                SELECT
                    Id,
                    NomeDoJogo,
                    Genero,
                    AnoLancamento,
                    desenvolvedora,
                    Preco,
                    ativo
                FROM Jogos
                WHERE ativo = 1
                ORDER BY NomeDoJogo
                """;

            using var connection = _context.CreateConnection();

            return connection.Query<Jogo>(sql).ToList();
        }
    }
}












