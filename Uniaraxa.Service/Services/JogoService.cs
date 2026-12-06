using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Interfaces;

namespace Uniaraxa.Service.Services
{
    public class JogoService : IJogoService
    {
        private readonly IJogoRepository _jogoRepository;

        public JogoService(IJogoRepository jogoRepository)
        {
            _jogoRepository = jogoRepository;
        }

        public List<Jogo> ObterTodos()
        {
            return _jogoRepository.ObterTodos();
        }

        public Jogo ObterPorId(int id)
        {
            return _jogoRepository.ObterPorId(id);
        }

        public void AdicionarJogo(Jogo jogo)
        {
            ArgumentNullException.ThrowIfNull(jogo);

            _jogoRepository.AdicionarJogo(jogo);
        }

        public void AtualizarJogo(Jogo jogo)
        {
            ArgumentNullException.ThrowIfNull(jogo);

            _jogoRepository.AtualizarJogo(jogo);
        }

        public void ExcluirJogo(int id)
        {
            _jogoRepository.ExcluirJogo(id);
        }

        public List<Jogo> ConsultarPorGenero(string genero)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(genero);

            return _jogoRepository.ConsultarPorGenero(genero);
        }

        public List<Jogo> ListarAtivos()
        {
            return _jogoRepository.ListarAtivos();
        }
    }
}