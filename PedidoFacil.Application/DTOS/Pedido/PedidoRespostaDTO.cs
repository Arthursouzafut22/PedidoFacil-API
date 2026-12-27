using PedidoFacil.Domain.Enums;

namespace PedidoFacil.Application.DTOS.Pedido
{
    public record PedidoRespostaDTO
    (
        Guid Id,
        StatusPedido Status,
        StatusPagamento StatusPagamento,
        string Endereco,
        decimal ValorTotal,
        string MotivoCancelamento,
        DateTime DataCriacao,
        List<ItensPedidoResposta> Itens
    );

    public record ItensPedidoResposta
    (
        Guid ProdutoId,
        string NomeProduto,
        int Quantidade,
        decimal PrecoUnitario,
        decimal SubTotal,
        string? Observacao
    );
}
