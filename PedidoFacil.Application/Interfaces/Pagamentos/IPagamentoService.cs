using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pagamento;

namespace PedidoFacil.Application.Interfaces.Pagamentos
{
    public interface IPagamentoService
    {
        Task<ApiResposta<CheckoutRespostaDTO>> CriarCheckout(Guid pedidoId, Guid usuarioId);
        Task ProcessarWebhook(string payload, string assinatura);
    }
}
