namespace PedidoFacil.Application.DTOS.Produto
{
    public record ProdutoRespostaDTO
    (   
        Guid Id,
        string? Nome,
        string Descricao,
        decimal Preco,
        bool Disponivel,
        string ImagemUrl,
        string Categoria
    );
}
