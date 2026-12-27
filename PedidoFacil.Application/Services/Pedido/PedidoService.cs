using Microsoft.Extensions.Logging;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Pedido;
using PedidoFacil.Application.Interfaces.Pagamentos;
using PedidoFacil.Application.Interfaces.Services;
using PedidoFacil.Application.Mappers;
using PedidoFacil.Domain.Enums;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Services.Pedidos
{
    public class PedidoService : IPedidoService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPagamentoGateway _pagamentoGateway;
        private readonly ILogger<PedidoService> _logger;

        public PedidoService(
            IProdutoRepository produtoRepository, 
            IPedidoRepository pedidoRepository,
            IPagamentoGateway pagamentoGateway,
            ILogger<PedidoService> logger)
        {
            _produtoRepository = produtoRepository;
            _pedidoRepository = pedidoRepository;
            _pagamentoGateway = pagamentoGateway;
            _logger = logger;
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
                _logger.LogWarning("Tentativa de criar um pedido informando um ID de produto inválido.");
                return ApiResposta<PedidoRespostaDTO>.NotFound(RespostaMensagem.ProdutosDoPedidoNaoEncontrados);
            }

            var produtosPorId = produtos.ToDictionary(p => p.Id);

            foreach (var item in dto.Itens)
            {
                pedido.AdicionarItem(produtosPorId[item.ProdutoId], item.Quantidade, item.Observacao);
            }

            pedido.AplicarFrete(dto.TipoEntrega);
            var pedidoCriado = await _pedidoRepository.Criar(pedido);
            var resposta = PedidoMapper.MapearParaPedidoRespostaDTO(pedidoCriado);

            _logger.LogInformation("Pedido {PedidoId} criado com sucesso pelo usuário {UsuarioId}", 
                pedidoCriado.Id, usuarioId);

            return ApiResposta<PedidoRespostaDTO>.Ok(resposta, RespostaMensagem.PedidoCriadoComSucesso);
        }

        public async Task<ApiResposta<ListaPaginada<PedidoItens>>> MeusPedidos
            (int pagina, int tamanho, Guid usuarioId)
        {
            var pedidos = await _pedidoRepository.BuscarTodosMeusPedidos(pagina, tamanho, usuarioId);
            var resposta = pedidos.Mapear(PedidoMapper.MapearParaPedidoItens);

            return ApiResposta<ListaPaginada<PedidoItens>>.Ok(
                resposta, RespostaMensagem.PedidosEncontradosComSucesso);
        }

        public async Task<ApiResposta<PedidoRespostaDTO>> BuscarPedidoPorId(Guid? id, Guid usuarioId)
        {

            if (id == null || id == Guid.Empty)
            {
                _logger.LogWarning("Tentativa de consultar um pedido sem informa o ID.");
                return ApiResposta<PedidoRespostaDTO>.BadRequest(RespostaMensagem.IdPedidoNaoInformadoNaUrl);
            }

            var pedido = await _pedidoRepository.BuscarPedidoPorId(id);

            if (pedido is null)
            {
                _logger.LogWarning("Tentativa de consultar um pedido informando um ID inválido.");
                return ApiResposta<PedidoRespostaDTO>.NotFound(RespostaMensagem.PedidosNaoEncontrados);
            }

            if (usuarioId != pedido.ClienteId)
            {
                _logger.LogWarning(
                    "Usuário {UsuarioId} tentou acessar o pedido {PedidoId} pertencente a outro cliente.",
                    usuarioId, pedido.Id);

                return ApiResposta<PedidoRespostaDTO>.Forbidden(
                    RespostaMensagem.AcessoNegadoAoPedido);
            }

            var resposta = PedidoMapper.MapearParaPedidoRespostaDTO(pedido);

            return ApiResposta<PedidoRespostaDTO>.Ok(resposta, RespostaMensagem.PedidoEncontradoComSucesso);
        }

        public async Task<ApiResposta<string>> CancelarPedidoPorId(
            CancelarPedidoDTO dto, Guid? id, Guid usuarioId)
        {
            if (id == null || id == Guid.Empty)
            {
                _logger.LogWarning("Tentativa de cancelar um pedido sem informa o ID.");
                return ApiResposta<string>.BadRequest(RespostaMensagem.IdPedidoNaoInformadoNaUrl);
            }

            var pedido = await _pedidoRepository.BuscarPedidoPorId(id);

            if (pedido is null)
            {
                _logger.LogWarning("Tentativa de cancelar um pedido informando um ID inválido.");
                return ApiResposta<string>.NotFound(RespostaMensagem.PedidosNaoEncontrados);
            }

            if (usuarioId != pedido.ClienteId)
            {
                _logger.LogWarning(
                    "Usuário {UsuarioId} tentou acessar o pedido {PedidoId} pertencente a outro cliente.",
                    usuarioId, pedido.Id);

                return ApiResposta<string>.Forbidden(RespostaMensagem.AcessoNegadoAoPedido);
            }

            if(pedido.Status != StatusPedido.Pendente)
            {
                _logger.LogWarning("Tentativa de cancelar um pedido que não esta pendente.");
                return ApiResposta<string>.Conflict(RespostaMensagem.ApenasPedidosPendentesPodemSerCancelados);
            }

            if (pedido.StatusPagamento == StatusPagamento.Pago)
            {
                await _pagamentoGateway.EstornarAsync(pedido.TransacaoPagamentoId!);
                pedido.Cancelar();
                pedido.MarcarComoEstornado();
            }
            else
            {
                if (pedido.SessaoPagamentoId is not null)
                    await _pagamentoGateway.ExpirarCheckoutAsync(pedido.SessaoPagamentoId); // impede pagar depois

                pedido.Cancelar();
            }

            await _pedidoRepository.CancelarPedidoPorId(pedido);

            return ApiResposta<string>.Ok(null, RespostaMensagem.PedidoCanceladoComSucesso);
        }
    }
}
