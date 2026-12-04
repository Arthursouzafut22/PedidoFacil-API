using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Cardapio;

namespace PedidoFacil.Application.Interfaces
{
    public interface ICardapioService
    {
        Task<ApiResposta<IEnumerable<CardapioRespostaDTO>>> ObterCategoriasComProdutosAsync();
    }
}
