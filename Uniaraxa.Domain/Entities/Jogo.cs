using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uniaraxa.Domain.Entities
{
    public class Jogo
    {

        public int Id { get; set; }
        public string NomeDoJogo { get; set; }
        public string Genero { get; set; }
        public int AnoLancamento { get; set; }
        public string desenvolvedora { get; set; }
        public decimal Preco { get; set; }
        public bool ativo { get; set; }



    }
}
