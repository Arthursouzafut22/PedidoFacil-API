using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data.Configuration
{
    public class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
    {
        public void Configure(EntityTypeBuilder<ItemPedido> e)
        {
            e.ToTable("item_pedido");
            e.HasKey(x => x.Id);
            e.Property(x => x.NomeProduto).IsRequired().HasMaxLength(150);
            e.Property(x => x.PrecoUnitario).HasPrecision(10, 2);
            e.Property(x => x.Observacao).HasMaxLength(300);
            e.HasOne(x => x.Pedido)
             .WithMany(p => p.Itens)
             .HasForeignKey(x => x.PedidoId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Produto)
             .WithMany()
             .HasForeignKey(x => x.ProdutoId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
