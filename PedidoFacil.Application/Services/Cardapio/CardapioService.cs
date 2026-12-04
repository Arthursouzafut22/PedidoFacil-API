using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Cardapio;
using PedidoFacil.Application.Interfaces;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Application.Mappers;

namespace PedidoFacil.Application.Services.Cardapio
{
    public class CardapioService(ICardapioRepository repository) : ICardapioService
    {
        public async Task<ApiResposta<IEnumerable<CardapioRespostaDTO>>> ObterCategoriasComProdutosAsync()
        {
            var cardapio = await repository.ObterCategoriasComProdutosAsync();
            var resposta = cardapio.Select(c => CardapioMapper.MapearParaCardapioRespostaDTO(c));

            return ApiResposta<IEnumerable<CardapioRespostaDTO>>.Ok(
                resposta, RespostaMensagem.CardapioListadoComSucesso);
        }
    }
}
