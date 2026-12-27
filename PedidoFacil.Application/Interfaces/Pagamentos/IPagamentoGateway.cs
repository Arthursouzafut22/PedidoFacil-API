using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Interfaces.Pagamentos
{
        public record SessaoCheckout(string SessaoId, string Url);
        public record PagamentoConfirmadoEvento(Guid PedidoId, string TransacaoId);

        public interface IPagamentoGateway
        {
            Task<SessaoCheckout> CriarCheckoutAsync(Pedido pedido, CancellationToken ct = default);
            Task<string?> ObterUrlCheckoutAbertoAsync(string sessaoId, CancellationToken ct = default);
            Task ExpirarCheckoutAsync(string sessaoId, CancellationToken ct = default);
            Task EstornarAsync(string transacaoId, CancellationToken ct = default);
            PagamentoConfirmadoEvento? InterpretarWebhook(string payload, string assinatura);
        }
}
