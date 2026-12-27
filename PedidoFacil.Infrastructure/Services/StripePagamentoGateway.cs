using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PedidoFacil.Application.Exceptions;
using PedidoFacil.Application.Interfaces.Pagamentos;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Configuracao;
using Stripe;
using Stripe.Checkout;

namespace PedidoFacil.Infrastructure.Services
{
    public class StripePagamentoGateway : IPagamentoGateway
    {
        private readonly StripeSettings _settings;
        private readonly StripeClient _client;
        private readonly ILogger<StripePagamentoGateway> _logger;

        public StripePagamentoGateway(IOptions<StripeSettings> settings, ILogger<StripePagamentoGateway> logger)
        {
            _settings = settings.Value;
            _client = new StripeClient(_settings.SecretKey);
            _logger = logger;
        }

        public async Task<SessaoCheckout> CriarCheckoutAsync(Pedido pedido, CancellationToken ct = default)
        {
            var linhas = pedido.Itens
                .Select(i => Linha(i.NomeProduto, i.PrecoUnitario, i.Quantidade))
                .ToList();

            if (pedido.ValorFrete > 0)
                linhas.Add(Linha("Taxa de entrega", pedido.ValorFrete, 1));

            var metadata = new Dictionary<string, string> { ["pedido_id"] = pedido.Id.ToString() };

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                ClientReferenceId = pedido.Id.ToString(),
                Metadata = metadata,
                PaymentIntentData = new SessionPaymentIntentDataOptions
                {
                    Description = $"Pedido {pedido.Id}",
                    Metadata = metadata
                },
                LineItems = linhas,
                ExpiresAt = DateTime.UtcNow.AddMinutes(35),
                SuccessUrl = $"{_settings.SuccessUrl}?pedidoId={pedido.Id}",
                CancelUrl = $"{_settings.CancelUrl}?pedidoId={pedido.Id}"
            };

            var session = await new SessionService(_client).CreateAsync(options, cancellationToken: ct);
            return new SessaoCheckout(session.Id, session.Url);
        }

        public async Task<string?> ObterUrlCheckoutAbertoAsync(string sessaoId, CancellationToken ct = default)
        {
            var session = await new SessionService(_client).GetAsync(sessaoId, cancellationToken: ct);
            return session.Status == "open" ? session.Url : null;
        }

        public async Task ExpirarCheckoutAsync(string sessaoId, CancellationToken ct = default)
        {
            try
            {
                await new SessionService(_client).ExpireAsync(sessaoId, cancellationToken: ct);
            }
            catch (StripeException ex)
            {
                _logger.LogInformation(ex, "Sessão {Sessao} não pôde ser expirada.", sessaoId);
            }
        }

        public async Task EstornarAsync(string transacaoId, CancellationToken ct = default)
        {
            await new RefundService(_client).CreateAsync(
                new RefundCreateOptions { PaymentIntent = transacaoId },
                new RequestOptions { IdempotencyKey = $"refund-{transacaoId}" },
                ct);
        }

        public PagamentoConfirmadoEvento? InterpretarWebhook(string payload, string assinatura)
        {
            Event stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    payload, assinatura, _settings.WebhookSecret, throwOnApiVersionMismatch: false);
            }
            catch (StripeException ex)
            {
                throw new WebhookInvalidoException("Assinatura do webhook inválida.", ex);
            }

            if (stripeEvent.Type != "checkout.session.completed") return null;
            if (stripeEvent.Data.Object is not Session session) return null;
            if (session.PaymentStatus != "paid") return null;
            if (!Guid.TryParse(session.ClientReferenceId, out var pedidoId)) return null;

            return new PagamentoConfirmadoEvento(pedidoId, session.PaymentIntentId);
        }

        private static SessionLineItemOptions Linha(string nome, decimal valor, int quantidade) => new()
        {
            Quantity = quantidade,
            PriceData = new SessionLineItemPriceDataOptions
            {
                Currency = "brl",
                UnitAmount = (long)Math.Round(valor * 100m, MidpointRounding.AwayFromZero),
                ProductData = new SessionLineItemPriceDataProductDataOptions { Name = nome }
            }
        };
    }
}

