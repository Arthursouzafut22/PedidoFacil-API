using Microsoft.Extensions.Logging;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Produto;
using PedidoFacil.Application.Interfaces.Services;
using PedidoFacil.Application.Interfaces.Storage;
using PedidoFacil.Application.Mappers;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Services.Produto
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;
        private readonly ILogger<ProdutoService> _logger;
        private readonly ISupabaseStorageService _supaBaseService;
        public const int TamanhoMaximoImagemBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> TiposImagemPermitidos =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "image/jpeg",
                "image/png",
                "image/webp",
                "image/avif"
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
            CadastrarProdutoDTO dto,
            Guid usuarioId,
            CancellationToken ct
        )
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

            if (dto.Imagem.Length > TamanhoMaximoImagemBytes)
            {
                _logger.LogWarning("Tentativa de upload com arquivo com tamanho maior que 5 MB");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.TamanhoImagem);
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

        public async Task<ApiResposta<ListaPaginada<ProdutoRespostaDTO>>> BuscarProdutos(
            int pagina,
            int tamanho,
            Guid? categoriaId = null,
            string? busca = null
        )
        {
            var produtos = await _repository.BuscarProdutos(pagina, tamanho, categoriaId, busca);
            var respostas = produtos.Mapear(x => ProdutoMapper.MapearParaProdutoRespostaDTO(x));//

            return ApiResposta<ListaPaginada<ProdutoRespostaDTO>>.Ok(
                respostas, RespostaMensagem.ProdutosRetornadoComSucesso);
        }

        public async Task<ApiResposta<ProdutoRespostaDTO>> BuscarProdutoPorId(Guid? id)
        {
            if (id is null || id == Guid.Empty)
            {
                _logger.LogWarning("Tentativa de consultar um produto sem informa o ID.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.IdProdutoAusenteNaUrl);
            }

            var produto = await _repository.BuscarProdutoPorId(id);
            if (produto is null)
            {
                _logger.LogWarning("Tentativa de consultar um produto inexistente.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.ProdutoNaoEncontrado);
            }

            var resposta = ProdutoMapper.MapearParaProdutoRespostaDTO(produto);

            return ApiResposta<ProdutoRespostaDTO>.Ok(resposta, RespostaMensagem.ProdutosRetornadoComSucesso);
        }

        public async Task<ApiResposta<ProdutoRespostaDTO>> AtualizarProduto(
            AtualizarProdutoDTO dto,
            Guid? id,
            Guid usuarioId,
            CancellationToken ct
        )
        {
            if (id is null || id == Guid.Empty)
            {
                _logger.LogWarning("Tentativa de atualizar um produto sem informa o ID.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.IdProdutoAusenteNaUrl);
            }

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

            if (dto.Imagem.Length > TamanhoMaximoImagemBytes)
            {
                _logger.LogWarning("Tentativa de upload com arquivo com tamanho maior que 5 MB");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.TamanhoImagem);
            }

            var produto = await _repository.BuscarProdutoPorId(id);
            if (produto is null)
            {
                _logger.LogWarning("Tentativa de atualizar um produto inexistente.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.ProdutoNaoEncontrado);
            }

            var urlImagemAtual = produto.ImagemUrl;
            await using var stream = dto.Imagem.OpenReadStream();

            var novaImagemUrl = await _supaBaseService.AtualizarImagemAsync(
                urlImagemAtual,
                stream,
                dto.Imagem.FileName,
                dto.Imagem.ContentType,
                ct
            );

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;
            produto.Disponivel = dto.Disponivel;
            produto.ImagemUrl = novaImagemUrl;
            produto.Preco = dto.Preco;
            produto.AtualizadoPorUsuarioPorId = usuarioId;
            produto.DataUltimaAlteracao = DateTime.UtcNow;

            var atualizar = await _repository.Atualizar(produto);
            var resposta = ProdutoMapper.MapearParaProdutoRespostaDTO(atualizar!);

            return ApiResposta<ProdutoRespostaDTO>.Ok(resposta, RespostaMensagem.AtualizadoComSucesso);
        }

        public async Task<ApiResposta<ProdutoRespostaDTO>> AtualizarDisponibilidadeProduto(
            AtualizarDisponibilidadeDTO dto, 
            Guid? id, 
            Guid usuarioId)
        {
            if (id is null || id == Guid.Empty)
            {
                _logger.LogWarning("Tentativa de atualizar um produto sem informa o ID.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.IdProdutoAusenteNaUrl);
            }

            var produto = await _repository.BuscarProdutoPorId(id);
            if (produto is null)
            {
                _logger.LogWarning("Tentativa de atualizar um produto inexistente.");
                return ApiResposta<ProdutoRespostaDTO>.BadRequest(RespostaMensagem.ProdutoNaoEncontrado);
            }

            produto.Disponivel = dto.Disponibilidade;
            produto.AtualizadoPorUsuarioPorId = usuarioId;
            produto.DataUltimaAlteracao = DateTime.UtcNow;

            var atualizar = await _repository.AtualizarDisponibilidade(produto);
            var resposta = ProdutoMapper.MapearParaProdutoRespostaDTO(atualizar!);

            return ApiResposta<ProdutoRespostaDTO>.Ok(resposta, RespostaMensagem.AtualizadoComSucesso);
        }

        public async Task<ApiResposta<string>> DeletarProduto(Guid? id, CancellationToken ct)
        {
            if (id is null || id == Guid.Empty)
            {
                _logger.LogWarning("Tentativa de deletar um produto sem informa o ID.");
                return ApiResposta<string>.BadRequest(RespostaMensagem.IdProdutoAusenteNaUrl);
            }

            var produto = await _repository.BuscarProdutoPorId(id);
            if (produto is null)
            {
                _logger.LogWarning("Tentativa de deletar um produto inexistente.");
                return ApiResposta<string>.BadRequest(RespostaMensagem.ProdutoNaoEncontrado);
            }

            await _supaBaseService.RemoverImagemAsync(produto.ImagemUrl, ct);
            await _repository.Deletar(produto);
            return ApiResposta<string>.Ok(null, RespostaMensagem.ExcluidoComSucesso);
        }
    }
}
