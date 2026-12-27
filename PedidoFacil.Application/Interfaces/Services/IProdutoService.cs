using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Interfaces.Services
{
    public interface IProdutoService
    {
        Task<ApiResposta<ProdutoRespostaDTO>> CadastrarProduto(
            CadastrarProdutoDTO dto,
            Guid usuarioId,
            CancellationToken ct
        );
        Task<ApiResposta<ListaPaginada<ProdutoRespostaDTO>>> BuscarProdutos(
            int pagina,
            int tamanho,
            Guid? categoriaId = null,
            string? busca = null
        );
        Task<ApiResposta<ProdutoRespostaDTO>> BuscarProdutoPorId(
            Guid? id
        );
        Task<ApiResposta<ProdutoRespostaDTO>> AtualizarProduto(
            AtualizarProdutoDTO dto,
            Guid? id,
            Guid usuarioId,
            CancellationToken ct
        );
        Task<ApiResposta<ProdutoRespostaDTO>> AtualizarDisponibilidadeProduto(
            AtualizarDisponibilidadeDTO dto,
            Guid? id,
            Guid usuarioId
        );
        Task<ApiResposta<string>> DeletarProduto(
            Guid? id,
            CancellationToken ct
        );
    }
}
