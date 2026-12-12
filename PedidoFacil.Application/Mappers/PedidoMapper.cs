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
                pedido.Endereco,
                pedido.ValorTotal,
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

        public static MeusPedidosRespostaDTO MapearParaMeusPedidoRespostaDTO(
            IEnumerable<Pedido> pedidos)
        {
            return new MeusPedidosRespostaDTO(
                pedidos.Select(x => new PedidoItens(
                    x.Id,
                    x.Status,
                    x.ValorTotal,
                    x.Itens.Sum(q => q.Quantidade),
                    x.DataCriacao
                )).ToList()
            );
        }

    }
}