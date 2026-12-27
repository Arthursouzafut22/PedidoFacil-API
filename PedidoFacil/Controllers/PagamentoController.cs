using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.Exceptions;
using PedidoFacil.Application.Interfaces.Pagamentos;
using PedidoFacil.Extensions;

namespace PedidoFacil.Controllers
{
    [ApiController]
    [Route("api/pagamentos")]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoService _pagamentoService;

        public PagamentoController(IPagamentoService pagamentoService)
            => _pagamentoService = pagamentoService;

        [Authorize]
        [HttpPost("pedidos/{pedidoId:guid}/checkout")]
        public async Task<IActionResult> CriarCheckout(Guid pedidoId)
        {
            var usuarioId = User.GetId();
            var resposta = await _pagamentoService.CriarCheckout(pedidoId, usuarioId);

            return StatusCode(resposta.StatusCode, resposta);
        }

        [AllowAnonymous]
        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync();
            var assinatura = Request.Headers["Stripe-Signature"].ToString();

            try
            {
                await _pagamentoService.ProcessarWebhook(payload, assinatura);
                return Ok();
            }
            catch (WebhookInvalidoException)
            {
                return BadRequest();
            }
        }

        [AllowAnonymous]
        [HttpGet("sucesso")]
        public IActionResult Sucesso([FromQuery] Guid pedidoId)
           => Ok(new { mensagem = "Pagamento recebido! Aguardando confirmação.", pedidoId });

        [AllowAnonymous]
        [HttpGet("cancelado")]
        public IActionResult Cancelado([FromQuery] Guid pedidoId)
            => Ok(new { mensagem = "Pagamento cancelado.", pedidoId });
    }
}
