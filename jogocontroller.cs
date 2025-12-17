using Application.Interfaces;
using Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogoController : ControllerBase
    {
        private readonly IJogoService _service;

        public JogoController(IJogoService service)
        {
            _service = service;
        }

        [HttpPost("RegistrarJogo")]
        public IActionResult RegistrarJogo([FromBody] Jogo jogo)
        {
            _service.RegistrarJogo(jogo);
            return Ok("Jogo registrado com sucesso");
        }

        [HttpGet("ListarTodosJogos")]
        public IActionResult ListarTodosJogos()
        {
            var jogos = _service.ListarTodosJogos();
            return Ok(jogos);
        }
    }
}
