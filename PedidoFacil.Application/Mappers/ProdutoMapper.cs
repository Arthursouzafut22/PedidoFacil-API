using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Mappers
{
    public class ProdutoMapper
    {
        public static Produto ModeloProduto(CadastrarProdutoDTO dto, string imagemUrl, Guid usuarioId)
        {
            return new Produto()
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Disponivel = dto.Disponivel!.Value,
                Preco = dto.Preco,
                ImagemUrl = imagemUrl,
                CategoriaId = dto.CategoriaId!.Value,
                UsuarioId = usuarioId
            };
        }

        public static ProdutoRespostaDTO MapearParaProdutoRespostaDTO(Produto produto)
        {
            return new ProdutoRespostaDTO
                (
                   produto.Id,
                   produto!.Nome,
                   produto.Descricao,
                   produto.Preco,
                   produto.Disponivel,
                   produto.ImagemUrl,
                   produto.Categoria.Nome
                );
        }
    }
}
