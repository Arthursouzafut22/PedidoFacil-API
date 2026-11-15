using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Application.Interfaces;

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

        [HttpPost]
        [Consumes("multipart/form-data")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CadastrarProduto(
            [FromForm] CadastrarProdutoDTO dto, CancellationToken ct)
        {
            var usuarioId = User.FindFirst("id")!.Value;
            var produto = await _service.CadastrarProduto(dto, Guid.Parse(usuarioId), ct);
            return StatusCode(produto.StatusCode, produto);
        }
    }
}
