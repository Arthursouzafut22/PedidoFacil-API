namespace PedidoFacil.Application.Interfaces.Storage
{
    public interface ISupabaseStorageService
    {
        Task<string> EnviarImagemAsync(
        Stream arquivo,
        string nomeOriginal,
        string contentType,
        CancellationToken ct = default);
        Task<string> AtualizarImagemAsync(
        string? urlImagemAntiga,
        Stream arquivo,
        string nomeOriginal,
        string contentType,
        CancellationToken ct = default);
        Task RemoverImagemAsync(string imagemUrl, CancellationToken ct);
    }
}
