using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
     public     interface IJogoRepository
    {
        public List<Jogo> ObterTodos();
        public Jogo ObterPorId(int id);
        public void AdicionarJogo(Jogo jogo);
        public void AtualizarJogo(Jogo jogo);
        public void ExcluirJogo(int id);
        public List<Jogo> ConsultarPorGenero(string genero);
        public List<Jogo> ListarAtivos();




    }

}
