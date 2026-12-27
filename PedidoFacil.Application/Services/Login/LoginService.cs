using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PedidoFacil.Application.Common.Responses;
using PedidoFacil.Application.DTOS.Login;
using PedidoFacil.Application.Interfaces.Autenticacao;
using PedidoFacil.Application.Mappers;
using PedidoFacil.Application.Seguranca;
using PedidoFacil.Application.Services.Cliente;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using ClienteModel = PedidoFacil.Domain.Models.Usuario;

namespace PedidoFacil.Application.Services.Login
{
    public class LoginService : ILoginService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IRefreshTokenRepository _refreshTokens;
        private readonly ITokenService _token;
        private readonly ILogger<UsuarioService> _logger;
        private readonly IConfiguration _configuration;

        public LoginService(
            IUsuarioRepository repository,
            IRefreshTokenRepository refreshTokens,
            ITokenService token, ILogger<UsuarioService> logger,
            IConfiguration configuration)
        {
            _repository = repository;
            _refreshTokens = refreshTokens;
            _token = token;
            _logger = logger;
            _configuration = configuration;
        }
        public async Task<ApiResposta<LoginRespostaDTO>> Login(LoginDTO dto)
        {
            var clienteEncontrado = await _repository.EncontrarUsuarioPorEmail(dto.Email.ToLower());

            if (clienteEncontrado is null)
            {
                _logger.LogWarning("Tentativa de login com e-mail não cadastrado no banco de dados.");
                return ApiResposta<LoginRespostaDTO>.BadRequest(RespostaMensagem.EmailOuSenhaInvalido);
            }

            if (!BcryptService.VerificarSenha(dto.Senha, clienteEncontrado.SenhaHash))
            {
                _logger.LogWarning("Tentativa de login com senha incorreta.");
                return ApiResposta<LoginRespostaDTO>.Conflict(RespostaMensagem.EmailOuSenhaInvalido);
            }

            var token = await GerarTokens(clienteEncontrado);
            var expiracaoToken = _configuration.GetValue<int>("JwtSettings:ExpiracaoMinutos");
            var resposta = LoginMapper.MapearParaLoginRespostaDTO(token.AccessToken, token.RefreshToken, expiracaoToken);

            return ApiResposta<LoginRespostaDTO>.Ok(resposta, RespostaMensagem.LoginRealizadoComSucesso);
        }

        public async Task<ApiResposta<TokenRespostaDTO>> Refresh(string refreshToken)
        {
            var obterRefreshToken = await _refreshTokens.ObterPorTokenAsync(refreshToken);

            if (obterRefreshToken is null || !obterRefreshToken.EstaValido)
            {
                _logger.LogWarning("Tentativa de renovação de token com Refresh Token inexistente ou expirado.");
                return ApiResposta<TokenRespostaDTO>.Unauthorized(RespostaMensagem.RefreshTokenExpiradoOuInvalido);
            }

            var usuario = await _repository.EncontrarUsuarioPorId(obterRefreshToken.ClienteId);

            if (usuario is null)
            {
                _logger.LogWarning("Tentativa de renovação de token com cliente inexistente.");
                return ApiResposta<TokenRespostaDTO>.NotFound(RespostaMensagem.ClienteNaoEncontrado);
            }

            obterRefreshToken.EstaRevogado = true;
            await _refreshTokens.Atualizar(obterRefreshToken);

            var token = await GerarTokens(usuario);

            return ApiResposta<TokenRespostaDTO>.Ok(token, RespostaMensagem.LoginRealizadoComSucesso);
        }

        public async Task<TokenRespostaDTO> GerarTokens(ClienteModel cliente)
        {
            var accessToken = _token.GerarToken(cliente);
            var refreshToken = _token.GerarRefreshToken();

            var refresh = new RefreshToken
            {
                ClienteId = cliente.Id,
                Token = refreshToken,
                DataExpiracao = DateTime.UtcNow.AddDays(7)
            };

            await _refreshTokens.Adicionar(refresh);

            return new TokenRespostaDTO(accessToken, refreshToken);
        }

        public async Task<ApiResposta<string>> AlterarSenha(AlterarSenhaDTO dto, Guid usuarioId)
        {
            var usuario = await _repository.EncontrarUsuarioPorId(usuarioId);

            if (usuario is null)
            {
                _logger.LogWarning("Falha ao alterar senha: usuário inexistente. UserId: {UserId}", usuarioId);
                return ApiResposta<string>.NotFound(RespostaMensagem.ClienteNaoEncontrado);
            }

            if (!BcryptService.VerificarSenha(dto.SenhaAtual, usuario.SenhaHash))
            {
                _logger.LogWarning("Falha ao alterar senha: senha atual incorreta. UserId: {UserId}", usuarioId);
                return ApiResposta<string>.BadRequest(RespostaMensagem.SenhaAtualIncorreta);
            }

            if (BcryptService.VerificarSenha(dto.SenhaNova, usuario.SenhaHash))
            {
                return ApiResposta<string>.BadRequest(RespostaMensagem.NovaSenhaIgualAtual);
            }

            var novaSenhaHash = BcryptService.GerarHashSenha(dto.SenhaNova);

            usuario.SenhaHash = novaSenhaHash;
            await _repository.Atualizar(usuario);
            await _refreshTokens.RevogarTodosRefreshTokens(usuarioId);

            _logger.LogInformation("Senha alterada com sucesso. UserId: {UserId}", usuarioId);
            return ApiResposta<string>.Ok(null, "Senha alterada com sucesso.");
        }

    }
}
