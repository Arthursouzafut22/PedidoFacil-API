using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Cardapio;
using PedidoFacil.Application.Interfaces.Services;

namespace PedidoFacil.Controllers
{
    [ApiController]
    [Route("api/cardapio")]
    public class CardapioController(ICardapioService service) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary("Lista o cardápio")]
        [EndpointDescription("Retorna todas as categorias já com seus produtos, ordenadas pelo campo Ordem.")]
        [ProducesResponseType(typeof(ApiResposta<IEnumerable<CardapioRespostaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterCategoriasComProdutos()
        {
            var cardpaio = await service.ObterCategoriasComProdutosAsync();
            return StatusCode(cardpaio.StatusCode, cardpaio);
        }
    }
}
