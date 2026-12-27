using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Interfaces.Services
{
    public interface IPedidoService
    {
        Task<ApiResposta<PedidoRespostaDTO>> CriarPedido(CriarPedidoDTO dto, Guid usuarioId);
        Task<ApiResposta<ListaPaginada<PedidoItens>>> MeusPedidos
            (int pagina, int tamanho, Guid usuarioId);
        Task<ApiResposta<PedidoRespostaDTO>> BuscarPedidoPorId(Guid? id, Guid usuarioId);
        Task<ApiResposta<string>> CancelarPedidoPorId(CancelarPedidoDTO dto, Guid? id, Guid usuarioId);
    }
}
