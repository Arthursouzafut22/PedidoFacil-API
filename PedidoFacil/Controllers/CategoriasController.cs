using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.DTOS.Categoria;
using PedidoFacil.Application.Interfaces.Services;
using PedidoFacil.Extensions;

namespace PedidoFacil.Controllers
{
    [ApiController]
    [Route("api/categorias")]
    public class CategoriasController(ICategoriaService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> BuscarTodasCategoria()
        {
            var categorias = await service.BuscarTodasCategoria();
            return StatusCode(categorias.StatusCode, categorias);
        }

        [HttpGet("por-id/{id?}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> BuscarCategoriaPorId(Guid? id)
        {
            var categoria = await service.BuscarCategoriaPorId(id);
            return StatusCode(categoria.StatusCode, categoria);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> CadastrarCategoria([FromBody] CriarCategoriaDTO dto)
        {
            var categoria = await service.CadastrarCategoria(dto, User.GetId());
            return StatusCode(categoria.StatusCode, categoria);
        }

        [HttpPut("{id?}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> AtualizarCategoria(Guid? id, [FromBody] AtualizarCategoriaDTO dto)
        {
            var categoria = await service.AtualizarCategoria(dto, id, User.GetId());
            return StatusCode(categoria.StatusCode, categoria);
        }

        [HttpDelete("{id?}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult> DeletarCategoria(Guid id)
        {
            var categoria = await service.DeletarCategoria(id, User.GetId());
            return StatusCode(categoria.StatusCode, categoria);
        }
    }
}
