using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Application.Interfaces;
using PedidoFacil.Domain.Models;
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
        public async Task<IActionResult> CadastrarProduto(
            [FromForm] CadastrarProdutoDTO dto, CancellationToken ct)
        {
            var produto = await _service.CadastrarProduto(dto, User.GetId(), ct);
            return StatusCode(produto.StatusCode, produto);
        }
    }
}
