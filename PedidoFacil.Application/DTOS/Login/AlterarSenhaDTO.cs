using System.ComponentModel.DataAnnotations;

namespace PedidoFacil.Application.DTOS.Login
{
    public record AlterarSenhaDTO
    (
        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
        string SenhaAtual,

        [Required(ErrorMessage = "A nova senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A nova senha deve ter no mínimo 6 caracteres.")]
        string SenhaNova
    );
}
