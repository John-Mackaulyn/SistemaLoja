using System.Collections.Generic;

namespace ApiPedidos.Models
{
    public class Pedido
    {
        public int Id { get; set; }      //pk item pedido              
        public int ClienteId { get; set; }        //fk cliente      
        public DateTime Data { get; set; } = DateTime.UtcNow;
        public decimal ValorTotal { get; set; }         
        public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }
}
