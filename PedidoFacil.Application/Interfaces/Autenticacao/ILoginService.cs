using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Login;

namespace PedidoFacil.Application.Interfaces.Autenticacao
{
    public interface ILoginService
    {
        Task<ApiResposta<LoginRespostaDTO>> Login(LoginDTO dto);
        Task<ApiResposta<TokenRespostaDTO>> Refresh(string refreshToken);
        Task<ApiResposta<string>> AlterarSenha(AlterarSenhaDTO dto, Guid usuarioId);
    }
}
