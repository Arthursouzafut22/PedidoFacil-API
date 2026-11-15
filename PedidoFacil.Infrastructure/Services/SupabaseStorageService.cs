using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PedidoFacil.Application.Interfaces;
using PedidoFacil.Infrastructure.Settings;
using System.Net.Http.Headers;

namespace PedidoFacil.Infrastructure.Services
{
    public class SupabaseStorageService : ISupabaseStorageService
    {
        private readonly HttpClient _http;
        private readonly SupabaseSettings _settings;
        private readonly ILogger<SupabaseStorageService> _logger;

        public SupabaseStorageService(
            HttpClient http,
            IOptions<SupabaseSettings> options,
            ILogger<SupabaseStorageService> logger)
        {
            _http = http;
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
    }
}
