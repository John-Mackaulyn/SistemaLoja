using Microsoft.AspNetCore.Mvc;
using ApiPedidos.Data;
using ApiPedidos.Models;
using ApiPedidos.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetAll()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Itens)
                .OrderByDescending(p => p.Data)
                .ToListAsync();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> Get(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();
            return Ok(pedido);
        }

        [HttpPost]
        public async Task<ActionResult<Pedido>> Create([FromBody] CriarPedidoDto dto)
        {
            if (dto == null || dto.Itens == null || !dto.Itens.Any())
                return BadRequest("Pedido deve ter ao menos 1 item.");

            var pedido = new Pedido
            {
                ClienteId = dto.ClienteId,
                Data = DateTime.UtcNow
            };

            foreach (var item in dto.Itens)
            {
                var it = new ItemPedido
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = item.PrecoUnitario
                };
                pedido.Itens.Add(it);
            }

            pedido.ValorTotal = pedido.Itens.Sum(i => i.PrecoUnitario * i.Quantidade);

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = pedido.Id }, pedido);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pedido = await _context.Pedidos.Include(p => p.Itens).FirstOrDefaultAsync(p => p.Id == id);
            if (pedido == null) return NotFound();

            _context.ItensPedido.RemoveRange(pedido.Itens);
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
