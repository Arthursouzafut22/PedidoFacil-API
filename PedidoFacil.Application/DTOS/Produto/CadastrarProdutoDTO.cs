using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PedidoFacil.Application.DTOS.Produto
{
    public record CadastrarProdutoDTO(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    string Nome,

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    string Descricao,

    [Range(0.01, 100000, ErrorMessage = "O preço deve ser maior que zero.")]
    decimal Preco,

    [Required(ErrorMessage = "A disponibilidade é obrigatória.")]
    bool? Disponivel,

    [Required(ErrorMessage = "A imagem é obrigatória.")]
    IFormFile Imagem,

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    Guid? CategoriaId
    );
}
