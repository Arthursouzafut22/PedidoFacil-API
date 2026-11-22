using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data.Configuration
{
    public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> e)
        {
            e.ToTable("produto");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(150);
            e.Property(x => x.Descricao).HasMaxLength(500);
            e.Property(x => x.ImagemUrl).HasMaxLength(500);
            e.Property(x => x.Preco).HasPrecision(10, 2);
            e.HasOne(x => x.Categoria)
             .WithMany(c => c.Produtos)
             .HasForeignKey(x => x.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario)
             .WithMany()
             .HasForeignKey(x => x.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
