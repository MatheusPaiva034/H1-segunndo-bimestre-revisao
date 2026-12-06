using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Interfaces
{
    public interface IJogoService
    {
        List<Jogo> ObterTodos();

        Jogo ObterPorId(int id);

        void AdicionarJogo(Jogo jogo);

        void AtualizarJogo(Jogo jogo);

        void ExcluirJogo(int id);

        List<Jogo> ConsultarPorGenero(string genero);

        List<Jogo> ListarAtivos();
    }
}