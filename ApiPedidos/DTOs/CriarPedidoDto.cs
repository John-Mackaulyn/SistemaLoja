namespace ApiPedidos.DTOs
{
    public class CriarPedidoDto
    {
        public int ClienteId { get; set; }
        public List<CriarPedidoItemDto> Itens { get; set; } = new List<CriarPedidoItemDto>();
    }
}
