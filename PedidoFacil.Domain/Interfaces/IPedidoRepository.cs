using PedidoFacil.Domain.Models;

namespace PedidoFacil.Domain.Interfaces
{
    public interface IPedidoRepository
    {
        Task<Pedido> Criar(Pedido pedido);
        Task<IEnumerable<Pedido>> BuscarTodosPedidos(Guid usuarioId);
        Task<Pedido?> BuscarPedidoPorId(Guid? id);
    }
}
