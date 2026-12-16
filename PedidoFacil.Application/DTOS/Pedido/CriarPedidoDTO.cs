
using PedidoFacil.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace PedidoFacil.Application.DTOS.Pedido
{
    public record CriarPedidoDTO
    (
        [Required(ErrorMessage = "O endereço é obrigatório.")]
        [StringLength(300, MinimumLength = 5,
            ErrorMessage = "O endereço deve ter entre 5 e 300 caracteres.")]
        string Endereco,

        [EnumDataType(typeof(TipoEntrega), ErrorMessage = "Tipo de entrega inválido.")]
        TipoEntrega TipoEntrega,

        [Required(ErrorMessage = "A lista de itens é obrigatória.")]
        [MinLength(1, ErrorMessage = "O pedido deve ter pelo menos um item.")]
        List<Itens> Itens
    );

    public record Itens
    (
        [Required(ErrorMessage = "O produto é obrigatório.")]
        [param: NotEmptyGuid(ErrorMessage = "O ProdutoId não pode ser vazio.")]
        Guid ProdutoId,

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "A quantidade deve ser um número maior que zero.")]
        int Quantidade,

        [StringLength(500,
            ErrorMessage = "A observação deve ter no máximo 500 caracteres.")]
        string? Observacao = null
    );

    [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
    public sealed class NotEmptyGuidAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext context)
        {
            return value is Guid g && g != Guid.Empty
                ? ValidationResult.Success
                : new ValidationResult(
                    ErrorMessage ?? "Guid inválido.");
        }
    }
}
