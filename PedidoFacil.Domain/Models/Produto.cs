namespace PedidoFacil.Domain.Models
{
    public class Produto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UsuarioId { get; set; }
        public Guid AtualizadoPorUsuarioPorId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string ImagemUrl { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public bool Disponivel { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataUltimaAlteracao { get; set; }
        public Guid CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;
    }
}
