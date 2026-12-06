using PedidoFacil.Domain.Models;

namespace PedidoFacil.Domain.Interfaces
{
    public interface IPedidoRepository
    {
        Task<Pedido> Criar(Pedido pedido);
    }
}
