using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;
using PedidoFacil.Application.Interfaces;
using PedidoFacil.Application.Mappers;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Services.Pedidos
{
    public class PedidoService : IPedidoService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoService(IProdutoRepository produtoRepository, IPedidoRepository pedidoRepository)
        {
            _produtoRepository = produtoRepository;
            _pedidoRepository = pedidoRepository;
        }

        public async Task<ApiResposta<PedidoRespostaDTO>> CriarPedido(CriarPedidoDTO dto, Guid usuarioId)
        {
            var pedido = new Pedido
            {
                ClienteId = usuarioId,
                Endereco = dto.Endereco
            };

            var idsProdutos = dto.Itens
                .Select(x => x.ProdutoId)
                .Distinct()
                .ToList();

            var produtos = (await _produtoRepository.BuscarVariosProdutosPorId(idsProdutos)).ToList();

            if (idsProdutos.Count != produtos.Count)
            {
                return ApiResposta<PedidoRespostaDTO>.NotFound(RespostaMensagem.ProdutosDoPedidoNaoEncontrados);
            }

            var produtosPorId = produtos.ToDictionary(p => p.Id);

            foreach (var item in dto.Itens)
            {
                pedido.AdicionarItem(produtosPorId[item.ProdutoId], item.Quantidade, item.Observacao);
            }

            var pedidoCriado = await _pedidoRepository.Criar(pedido);
            var resposta = PedidoMapper.MapearParaPedidoRespostaDTO(pedidoCriado);

            return ApiResposta<PedidoRespostaDTO>.Ok(resposta, RespostaMensagem.PedidoCriadoComSucesso);
        }
    }
}
