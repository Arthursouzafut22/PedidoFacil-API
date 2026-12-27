using PedidoFacil.Application.DTOS.Pedido;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Mappers
{
    public class PedidoMapper
    {
        public static PedidoRespostaDTO MapearParaPedidoRespostaDTO(Pedido pedido)
        {
            return new PedidoRespostaDTO(
                pedido.Id,
                pedido.Status,
                pedido.StatusPagamento,
                pedido.Endereco,
                pedido.ValorTotal,
                pedido.MotivoCancelamento,
                pedido.DataCriacao,
                pedido.Itens.Select(x =>
                    new ItensPedidoResposta(
                        x.ProdutoId,
                        x.NomeProduto,
                        x.Quantidade,
                        x.PrecoUnitario,
                        x.SubTotal,
                        x.Observacao
                    )).ToList()
            );
        }

        public static PedidoItens MapearParaPedidoItens(Pedido pedido)
        {
            return new PedidoItens(
                pedido.Id,
                pedido.Status,
                pedido.ValorTotal,
                pedido.Itens.Sum(i => i.Quantidade),
                pedido.DataCriacao);
        }
    }
}