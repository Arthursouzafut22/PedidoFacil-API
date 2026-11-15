namespace PedidoFacil.Application.Interfaces
{
    public interface ISupabaseStorageService
    {
        Task<string> EnviarImagemAsync(
        Stream arquivo,
        string nomeOriginal,
        string contentType,
        CancellationToken ct = default);
    }
}
