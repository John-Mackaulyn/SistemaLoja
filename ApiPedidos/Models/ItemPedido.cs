namespace ApiPedidos.Models
{
    public class ItemPedido
    {
        public int Id { get; set; }       //pk item     
        public int PedidoId { get; set; }      //fk pedido
        public int ProdutoId { get; set; }     //fk produto 
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

    }
}
