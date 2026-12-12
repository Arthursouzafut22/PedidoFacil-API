using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;
using PedidoFacil.Application.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Extensions;

namespace PedidoFacil.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController(IPedidoService service) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        [EndpointSummary("Cria um pedido")]
        [EndpointDescription("Cria um novo pedido com os itens informados. Os preços são calculados " +
            "no servidor a partir dos produtos cadastrados, e só é possível pedir produtos disponíveis.")]
        [ProducesResponseType(typeof(ApiResposta<PedidoRespostaDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResposta<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResposta<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoDTO dto)
        {
            var pedido = await service.CriarPedido(dto, User.GetId());
            return StatusCode(pedido.StatusCode, pedido);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> MeusPedidos()
        {
            var pedido = await service.MeusPedidos(User.GetId());
            return StatusCode(pedido.StatusCode, pedido);
        }

        [HttpGet("por-id/{id?}")]
        [Authorize]
        public async Task<IActionResult> BuscarPedidoPorId(Guid? id)
        {
            var pedido = await service.BuscarPedidoPorId(id, User.GetId());
            return StatusCode(pedido.StatusCode, pedido);
        }
    }
}
