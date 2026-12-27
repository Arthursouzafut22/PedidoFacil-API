using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data.Configuration
{
    public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> e)
        {
            e.ToTable("pedido");
            e.HasKey(x => x.Id);
            e.Property(x => x.ValorTotal).HasPrecision(10, 2);
            e.Property(x => x.Endereco).IsRequired().HasMaxLength(300);
            e.Property(x => x.TipoEntrega).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.StatusPagamento).HasConversion<string>().HasMaxLength(30);
            e.HasOne(x => x.Cliente)
             .WithMany(c => c.Pedidos)
             .HasForeignKey(x => x.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Status);
            e.HasIndex(x => x.ClienteId);
        }
    }
}
