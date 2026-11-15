using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PedidoFacil.Application.DTOS.Produto
{
    public record CadastrarProdutoDTO
    (
        [Required(ErrorMessage = "O nome é obrigatório.")]
        string Nome,

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        string Descricao,

        [Required(ErrorMessage = "O preço é obrigatório.")]
        decimal Preco,

        [Required(ErrorMessage = "A disponibilidade é obrigatória.")]
        bool Disponivel,

        [Required(ErrorMessage = "A imagem é obrigatória.")]
        IFormFile Imagem,

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        Guid CategoriaId,

        [Required(ErrorMessage = "O usuário é obrigatório.")]
        Guid UsuarioId
    );
}
