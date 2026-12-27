using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PedidoFacil.Application.Interfaces.Storage;
using PedidoFacil.Infrastructure.Settings;
using Supabase.Storage;
using System.Net.Http.Headers;
using System.Net.Sockets;

namespace PedidoFacil.Infrastructure.Services
{
    public class SupabaseStorageService : ISupabaseStorageService
    {
        private readonly HttpClient _http;
        private readonly Supabase.Client _supabase;
        private readonly SupabaseSettings _settings;
        private readonly ILogger<SupabaseStorageService> _logger;

        public SupabaseStorageService(
            Supabase.Client supabase,
            HttpClient http,
            IOptions<SupabaseSettings> options,
            ILogger<SupabaseStorageService> logger)
        {
            _http = http;
            _supabase = supabase;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<string> EnviarImagemAsync(
        Stream arquivo,
        string nomeOriginal,
        string contentType,
        CancellationToken ct = default)
        {
            var extensao = Path.GetExtension(nomeOriginal);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var endpoint = $"storage/v1/object/{_settings.Bucket}/{nomeArquivo}";

            using var content = new StreamContent(arquivo);
            content.Headers.ContentType = new MediaTypeHeaderValue(contentType);

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = content
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.ServiceKey);

            using var resposta = await _http.SendAsync(request, ct);

            if (!resposta.IsSuccessStatusCode)
            {
                var erro = await resposta.Content.ReadAsStringAsync(ct);
                _logger.LogError("Falha no upload para o Supabase. Status {Status}: {Erro}",
                    (int)resposta.StatusCode, erro);
                throw new InvalidOperationException("Não foi possível enviar a imagem.");
            }

            return $"{_settings.Url}/storage/v1/object/public/{_settings.Bucket}/{nomeArquivo}";
        }

        public async Task<string> AtualizarImagemAsync(
        string? urlImagemAntiga,
        Stream arquivo,
        string nomeOriginal,
        string contentType,
        CancellationToken ct = default)
        {
            var extensao = Path.GetExtension(nomeOriginal);
            var nomeNovoArquivo = $"{Guid.NewGuid()}{extensao}";

            using var ms = new MemoryStream();
            await arquivo.CopyToAsync(ms, ct);

            var bucket = _supabase.Storage.From(_settings.Bucket);

            await bucket.Upload(ms.ToArray(), nomeNovoArquivo,
                new Supabase.Storage.FileOptions
                {
                    ContentType = contentType,
                    Upsert = false
                });


            if (!string.IsNullOrEmpty(urlImagemAntiga))
            {
                var pathAntigo = ExtrairPath(urlImagemAntiga);

                if (pathAntigo is not null)
                {
                    try
                    {
                        await bucket.Remove(new List<string> { pathAntigo });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Falha ao remover imagem antiga {Path}", pathAntigo);
                    }
                }
            }

            return bucket.GetPublicUrl(nomeNovoArquivo);
        }

        public async Task RemoverImagemAsync(string imagemUrl, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(imagemUrl))
                return;

            ct.ThrowIfCancellationRequested();

            var caminho = ExtrairPath(imagemUrl);
            var bucket = _supabase.Storage.From(_settings.Bucket);

            try
            {
                await bucket.Remove(new List<string> { caminho });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao remover imagem {Caminho}", caminho);
            }
        }

        private string? ExtrairPath(string url)
        {
            var marcador = $"/{_settings.Bucket}/";
            var index = url.IndexOf(marcador, StringComparison.Ordinal);

            return index < 0 ? null : url[(index + marcador.Length)..];
        }
    }
}
