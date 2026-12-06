using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Interfaces;

namespace Uniaraxa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogosController : ControllerBase
    {
        private readonly IJogoService _jogoService;

        public JogosController(IJogoService jogoService)
        {
            _jogoService = jogoService;
        }

        [HttpGet]
        public ActionResult<List<Jogo>> ObterTodos()
        {
            return Ok(_jogoService.ObterTodos());
        }

        [HttpGet("{id:int}")]
        public ActionResult<Jogo> ObterPorId(int id)
        {
            try
            {
                return Ok(_jogoService.ObterPorId(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("genero/{genero}")]
        public ActionResult<List<Jogo>> ConsultarPorGenero(string genero)
        {
            return Ok(_jogoService.ConsultarPorGenero(genero));
        }

        [HttpGet("ativos")]
        public ActionResult<List<Jogo>> ListarAtivos()
        {
            return Ok(_jogoService.ListarAtivos());
        }

        [HttpPost]
        public ActionResult AdicionarJogo(Jogo jogo)
        {
            _jogoService.AdicionarJogo(jogo);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = jogo.Id },
                jogo);
        }

        [HttpPut("{id:int}")]
        public IActionResult AtualizarJogo(int id, Jogo jogo)
        {
            if (id != jogo.Id)
            {
                return BadRequest("O Id da rota é diferente do Id do jogo.");
            }

            try
            {
                _jogoService.AtualizarJogo(jogo);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult ExcluirJogo(int id)
        {
            try
            {
                _jogoService.ExcluirJogo(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}