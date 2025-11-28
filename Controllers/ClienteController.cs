using AgendaApi.Entities;
using AgendaApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AgendaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly ClienteRepository _repo;
        public ClientesController(ClienteRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var c = _repo.GetById(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.Nome)) return BadRequest("Nome é obrigatório");
            var id = _repo.Create(c);
            c.Id = id;
            return CreatedAtAction(nameof(Get), new { id = id }, c);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Cliente c)
        {
            var exists = _repo.GetById(id);
            if (exists == null) return NotFound();
            _repo.Update(id, c);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var exists = _repo.GetById(id);
            if (exists == null) return NotFound();
            _repo.Delete(id);
            return NoContent();
        }
    }
}
