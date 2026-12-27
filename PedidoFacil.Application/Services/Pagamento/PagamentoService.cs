using Microsoft.Extensions.Logging;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pagamento;
using PedidoFacil.Application.Interfaces.Pagamentos;
using PedidoFacil.Domain.Enums;
using PedidoFacil.Domain.Interfaces;

namespace PedidoFacil.Application.Services.Pagamento
{
    public class PagamentoService : IPagamentoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPagamentoGateway _gateway;
        private readonly ILogger<PagamentoService> _logger;

        public PagamentoService(IPedidoRepository pedidoRepository,
            IPagamentoGateway gateway, ILogger<PagamentoService> logger)
        {
            _pedidoRepository = pedidoRepository;
            _gateway = gateway;
            _logger = logger;
        }

        public async Task<ApiResposta<CheckoutRespostaDTO>> CriarCheckout(Guid pedidoId, Guid usuarioId)
        {
            var pedido = await _pedidoRepository.BuscarPedidoPorId(pedidoId);

            if (pedido is null)
            {
                return ApiResposta<CheckoutRespostaDTO>.NotFound(RespostaMensagem.PedidosNaoEncontrados);
            }

            if (pedido.ClienteId != usuarioId)
            {
                _logger.LogWarning(
                    "Usuário {UsuarioId} tentou pagar o pedido {PedidoId} de outro cliente.",
                    usuarioId, pedido.Id);
                return ApiResposta<CheckoutRespostaDTO>.Forbidden(RespostaMensagem.AcessoNegadoAoPedido);
            }

            if (pedido.Status != StatusPedido.Pendente || pedido.StatusPagamento != StatusPagamento.Pendente)
            {
                return ApiResposta<CheckoutRespostaDTO>.Conflict(RespostaMensagem.PedidoNaoPodeSerPago);
            }

            if (pedido.SessaoPagamentoId is not null)
            {
                var urlExistente = await _gateway.ObterUrlCheckoutAbertoAsync(pedido.SessaoPagamentoId);
                if (urlExistente is not null)
                    return ApiResposta<CheckoutRespostaDTO>.Ok(
                        new CheckoutRespostaDTO(pedido.Id, urlExistente),
                        RespostaMensagem.CheckoutCriadoComSucesso);
            }

            var sessao = await _gateway.CriarCheckoutAsync(pedido);

            pedido.DefinirSessaoPagamento(sessao.SessaoId);
            await _pedidoRepository.Atualizar(pedido);

            _logger.LogInformation("Checkout criado para o pedido {PedidoId}", pedido.Id);

            return ApiResposta<CheckoutRespostaDTO>.Ok(
                new CheckoutRespostaDTO(pedido.Id, sessao.Url),
                RespostaMensagem.CheckoutCriadoComSucesso);
        }

        public async Task ProcessarWebhook(string payload, string assinatura)
        {
            var evento = _gateway.InterpretarWebhook(payload, assinatura);
            if (evento is null) return;

            var pedido = await _pedidoRepository.BuscarPedidoPorId(evento.PedidoId);
            if (pedido is null)
            {
                _logger.LogWarning("Webhook de pagamento para pedido inexistente {PedidoId}", evento.PedidoId);
                return;
            }

            if (pedido.StatusPagamento != StatusPagamento.Pendente)
            {
                if (pedido.TransacaoPagamentoId != evento.TransacaoId)
                {
                    // Segundo pagamento para o mesmo pedido: devolve o dinheiro
                    _logger.LogError("Pagamento duplicado {Transacao} no pedido {PedidoId}. Estornando.",
                        evento.TransacaoId, pedido.Id);
                    await _gateway.EstornarAsync(evento.TransacaoId);
                }
                return;
            }

            pedido.ConfirmarPagamento(evento.TransacaoId);

            // Pagou depois de o pedido ter sido cancelado/recusado: devolve o dinheiro
            if (pedido.Status != StatusPedido.Pendente)
            {
                _logger.LogWarning("Pedido {PedidoId} pago após ficar {Status}. Estornando.",
                    pedido.Id, pedido.Status);
                await _gateway.EstornarAsync(evento.TransacaoId);
                pedido.MarcarComoEstornado();
            }

            await _pedidoRepository.Atualizar(pedido);
            _logger.LogInformation("Pagamento confirmado para o pedido {PedidoId}", pedido.Id);
        }
    }
}
