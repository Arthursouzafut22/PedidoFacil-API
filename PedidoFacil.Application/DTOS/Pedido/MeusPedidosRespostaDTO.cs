using PedidoFacil.Domain.Enums;

namespace PedidoFacil.Application.DTOS.Pedido
{
    public record MeusPedidosRespostaDTO
    (
        List<PedidoItens> Itens
    );

    public record PedidoItens
    (
        Guid Id,
        StatusPedido Status,
        decimal ValorTotal,
        int QuantidadeItens,
        DateTime DataCriacao
    );
}
