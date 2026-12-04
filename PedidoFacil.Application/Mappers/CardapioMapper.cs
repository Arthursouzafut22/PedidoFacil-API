using PedidoFacil.Application.DTOS.Cardapio;
using PedidoFacil.Domain.Models;
using PedidoFacil.Application.DTOS.Produto;

namespace PedidoFacil.Application.Mappers
{
    public class CardapioMapper
    {
        public static CardapioRespostaDTO MapearParaCardapioRespostaDTO(Categoria c)
        {
            return new CardapioRespostaDTO(
                c.Id,
                c.Nome,
                c.Ordem,
                c.Produtos.Select(x => new ProdutoRespostaDTO(
                    x.Id,
                    x.Nome,
                    x.Descricao,
                    x.Preco,
                    x.Disponivel,
                    x.ImagemUrl,
                    c.Nome
                )).ToList()
            );
        }
    }
}
