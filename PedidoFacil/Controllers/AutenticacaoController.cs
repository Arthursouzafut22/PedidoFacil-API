using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidoFacil.Application.DTOS.Cliente;
using PedidoFacil.Application.DTOS.Login;
using PedidoFacil.Application.Interfaces.Autenticacao;
using PedidoFacil.Application.Interfaces.Services;
using PedidoFacil.Extensions;

namespace PedidoFacil.Controllers
{
    [ApiController]
    [Route("api/autenticacao")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly ILoginService _loginService;
        public AutenticacaoController(IUsuarioService service, ILoginService loginService)
        {
            _usuarioService = service;
            _loginService = loginService;
        }

        [HttpPost("registrar")]
        public async Task<ActionResult> Registrar([FromBody] CriarUsuarioDTO dto)
        {
            var usuario = await _usuarioService.Registrar(dto);
            return StatusCode(usuario.StatusCode, usuario);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDTO dto)
        {
            var login = await _loginService.Login(dto);
            return StatusCode(login.StatusCode, login);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshDTO refreshToken)
        {
            var refresh = await _loginService.Refresh(refreshToken.RefreshToken);
            return StatusCode(refresh.StatusCode, refresh);
        }

        [HttpPatch("alterar-senha")]
        [Authorize]
        [EndpointSummary("Altera a senha do usuário autenticado")]
        [EndpointDescription("Permite que o usuário logado altere sua senha, " +
            "desde que informe corretamente a senha atual.")]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaDTO dto)
        {
            var usuario = await _loginService.AlterarSenha(dto, User.GetId());
            return StatusCode(usuario.StatusCode, usuario);
        }
    }
}
