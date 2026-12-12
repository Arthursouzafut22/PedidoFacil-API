using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;

namespace PedidoFacil.Application.Interfaces
{
    public interface IPedidoService
    {
        Task<ApiResposta<PedidoRespostaDTO>> CriarPedido(CriarPedidoDTO dto, Guid usuarioId);
        Task<ApiResposta<MeusPedidosRespostaDTO>> MeusPedidos(Guid usuarioId);
        Task<ApiResposta<PedidoRespostaDTO>> BuscarPedidoPorId(Guid? id, Guid usuarioId);
    }
}
