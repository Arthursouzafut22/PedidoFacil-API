using PedidoFacil.Domain.Models;

namespace PedidoFacil.Application.Interfaces.Autenticacao
{
    public interface ITokenService
    {
        string GerarToken(Usuario usuario);
        string GerarRefreshToken();
    }
}
