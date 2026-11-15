using Microsoft.Extensions.Logging;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Application.Interfaces;
using PedidoFacil.Application.Mappers;
using PedidoFacil.Domain.Interfaces;
using ProdutoModel = PedidoFacil.Domain.Models.Produto;

namespace PedidoFacil.Application.Services.Produto
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;
        private readonly ILogger<ProdutoService> _logger;
        private readonly ISupabaseStorageService _supaBaseService;
        private static readonly HashSet<string> TiposImagemPermitidos =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

        public ProdutoService(
            IProdutoRepository repository,
            ILogger<ProdutoService> logger,
            ISupabaseStorageService supaBaseService)
        {
            _repository = repository;
            _logger = logger;
            _supaBaseService = supaBaseService;
        }

        public async Task<ApiResposta<ProdutoRespostaDTO>> CadastrarProduto(
            CadastrarProdutoDTO dto, Guid usuarioId, CancellationToken ct)
        {

            if (dto.Imagem is null || dto.Imagem.Length == 0)
            {
                _logger.LogWarning("Tentativa de upload com arquivo nulo ou vazio.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.ImagemNaoEnviada);
            }

            if (!TiposImagemPermitidos.Contains(dto.Imagem.ContentType))
            {
                _logger.LogWarning("Tentativa de upload com tipo de arquivo não permitido");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.FormatoImagemInvalido);
            }

            await using var stream = dto.Imagem.OpenReadStream();
            var imagemUrl = await _supaBaseService.EnviarImagemAsync(
                stream,
                dto.Imagem.FileName,
                dto.Imagem.ContentType,
                ct
            );

            var produto = ProdutoMapper.ModeloProduto(dto, imagemUrl, usuarioId);

            var criarProduto = await _repository.Cadastrar(produto);
            var resposta = ProdutoMapper.MapearParaProdutoRespostaDTO(criarProduto!);

            return ApiResposta<ProdutoRespostaDTO>.Ok(resposta, RespostaMensagem.ProdutoCadastradoComSucesso);

        }

    }
}
