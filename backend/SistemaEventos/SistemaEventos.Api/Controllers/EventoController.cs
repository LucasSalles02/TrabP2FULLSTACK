using Microsoft.AspNetCore.Mvc;
using SistemaEventos.Dominio.Entidades;
using SistemaEventos.Servico.Interfaces;

namespace SistemaEventos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoController : ControllerBase
    {
        private readonly IEventoServico _eventoServico;

        public EventoController(IEventoServico eventoServico)
        {
            _eventoServico = eventoServico;
        }

        [HttpGet]
        public IActionResult Listar() => Ok(_eventoServico.ObterTodos());

        [HttpGet("{id}")]
        public IActionResult Obter(int id)
        {
            var evento = _eventoServico.ObterPorId(id);
            if (evento == null) return NotFound();
            return Ok(evento);
        }

        [HttpPost]
        public IActionResult Adicionar([FromBody] Evento evento)
        {
            _eventoServico.Adicionar(evento);
            return Ok(evento);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] Evento evento)
        {
            evento.Id = id;
            _eventoServico.Atualizar(evento);
            return Ok(evento);
        }

        [HttpDelete("{id}")]
        public IActionResult Remover(int id)
        {
            _eventoServico.Remover(id);
            return NoContent();
        }
    }
}
