using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Application.Interfaces.Services;
using PedidoFacil.Extensions;

namespace PedidoFacil.Controllers
{
    [ApiController]
    [Route("api/produtos")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutosController(IProdutoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> BuscarProdutos(
           [FromQuery] Guid categoriaId,
           [FromQuery] int pagina = 1,
           [FromQuery] int tamanho = 10,
           [FromQuery] string? busca = null)
        {
            var produtos = await _service.BuscarProdutos(pagina, tamanho, categoriaId, busca);
            return StatusCode(produtos.StatusCode, produtos);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Administrador")]
        [EndpointSummary("Cadastra um produto")]
        [EndpointDescription("Cadastra um novo produto no cardápio, com imagem. Disponível apenas para administradores.")]
        [ProducesResponseType(typeof(ApiResposta<ProdutoRespostaDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResposta<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResposta<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CadastrarProduto(
            [FromForm] CadastrarProdutoDTO dto, CancellationToken ct)
        {
            var produto = await _service.CadastrarProduto(dto, User.GetId(), ct);
            return StatusCode(produto.StatusCode, produto);
        }

        [HttpGet("{id?}")]
        public async Task<IActionResult> BuscarProdutoPorId(Guid? id)
        {
            var produto = await _service.BuscarProdutoPorId(id);
            return StatusCode(produto.StatusCode, produto);
        }

        [HttpPut("{id?}")]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> AtualizarProduto(
           [FromForm] AtualizarProdutoDTO dto,
           [FromRoute] Guid? id,
           CancellationToken ct)
        {
            var produto = await _service.AtualizarProduto(dto, id, User.GetId(), ct);
            return StatusCode(produto.StatusCode, produto);
        }

        [HttpPatch("{id?}/disponibilidade")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> AtualizarDisponibilidadeProduto(
            [FromBody] AtualizarDisponibilidadeDTO dto, Guid? id)
        {
            var produto = await _service.AtualizarDisponibilidadeProduto(dto, id, User.GetId());
            return StatusCode(produto.StatusCode, produto);
        }

        [HttpDelete("{id?}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeletarProduto(Guid? id, CancellationToken ct)
        {
            var produto = await _service.DeletarProduto(id, ct);
            return StatusCode(produto.StatusCode, produto);
        }

    }
}
