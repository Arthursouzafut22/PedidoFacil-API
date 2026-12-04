using PedidoFacil.Application.DTOS.Produto;

namespace PedidoFacil.Application.DTOS.Cardapio
{
    public record CardapioRespostaDTO
    (
        Guid Id,
        string Nome,
        int Ordem,
        IEnumerable<ProdutoRespostaDTO> Produtos
    );
}
