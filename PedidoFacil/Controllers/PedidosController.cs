using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;
using PedidoFacil.Application.Interfaces.Services;
using PedidoFacil.Domain.Models;
using PedidoFacil.Extensions;
using System.ComponentModel.DataAnnotations;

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
        [EndpointSummary("Lista os pedidos do usuário logado")]
        [EndpointDescription("Retorna de forma paginada apenas os pedidos do usuário autenticado. " +
            "O usuário é identificado pelo token, então não é necessário informar o id.")]
        [ProducesResponseType(typeof(ApiResposta<ListaPaginada<PedidoItens>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResposta<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> MeusPedidos(
        [FromQuery, Range(1, int.MaxValue)] int pagina = 1,
        [FromQuery, Range(1, 50)] int tamanho = 10)
        {
            var usuarioId = User.GetId();
            var resposta = await service.MeusPedidos(pagina, tamanho, usuarioId);
            return StatusCode(resposta.StatusCode, resposta);
        }

        [HttpGet("por-id/{id?}")]
        [Authorize]
        public async Task<IActionResult> BuscarPedidoPorId(Guid? id)
        {
            var usuarioId = User.GetId();
            var pedido = await service.BuscarPedidoPorId(id, usuarioId);
            return StatusCode(pedido.StatusCode, pedido);
        }

        [HttpDelete("{id?}")]
        [Authorize]
        public async Task<IActionResult> CancelarPedidoPorId([FromBody] CancelarPedidoDTO dto, Guid? id)
        {
            var usuarioId = User.GetId();
            var pedido = await service.CancelarPedidoPorId(dto, id, usuarioId);
            return StatusCode(pedido.StatusCode, pedido);
        }
    }
}
