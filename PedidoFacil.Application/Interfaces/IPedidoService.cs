using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;

namespace PedidoFacil.Application.Interfaces
{
    public interface IPedidoService
    {
        Task<ApiResposta<PedidoRespostaDTO>> CriarPedido(CriarPedidoDTO dto, Guid usuarioId);
    }
}
