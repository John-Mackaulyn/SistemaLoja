using Microsoft.AspNetCore.Mvc;
using ApiClientes.Models;
using System.Collections.Generic;
using System.Linq;

namespace ApiClientes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class ClientesController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente>();
        private static int nextId = 1;

        [HttpGet]
        public ActionResult<List<Cliente>> GetTodos()
        {
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public ActionResult<Cliente> GetPorId(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        [HttpPost]
        public ActionResult<Cliente> Criar([FromBody] Cliente novo)
        {
            novo.Id = nextId++;
            clientes.Add(novo);
            return CreatedAtAction(nameof(GetPorId), new { id = novo.Id }, novo);
        }

        [HttpPut("{id}")]
        public ActionResult<Cliente> Atualizar(int id, [FromBody] Cliente atualizacao)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return NotFound();

            cliente.Nome = atualizacao.Nome;
            cliente.Email = atualizacao.Email;
            return Ok(cliente);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return NotFound();

            clientes.Remove(cliente);
            return NoContent();
        }

    }
}