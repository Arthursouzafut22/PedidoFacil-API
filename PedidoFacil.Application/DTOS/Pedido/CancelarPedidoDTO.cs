using PedidoFacil.Domain.Enums;

namespace PedidoFacil.Application.DTOS.Pedido
{
    public record CancelarPedidoDTO
    (
        StatusPedido Status,
        string? MotivoCancelamento
    );
}
