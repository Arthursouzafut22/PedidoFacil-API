using PedidoFacil.Domain.Models;

namespace PedidoFacil.Domain.Interfaces
{
    public interface IPedidoRepository
    {
        Task<Pedido> Criar(Pedido pedido);
        Task<ListaPaginada<Pedido>> BuscarTodosMeusPedidos(int pagina, int tamanho, Guid usuarioId);
        Task<Pedido?> BuscarPedidoPorId(Guid? id);
        Task<Pedido?> CancelarPedidoPorId(Pedido pedido);
        Task Atualizar(Pedido pedido);
    }
}
