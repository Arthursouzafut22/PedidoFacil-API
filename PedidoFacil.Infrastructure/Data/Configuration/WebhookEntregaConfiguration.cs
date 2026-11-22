using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data.Configuration
{
    public class WebhookEntregaConfiguration : IEntityTypeConfiguration<WebhookEntrega>
    {
        public void Configure(EntityTypeBuilder<WebhookEntrega> e)
        {
            e.ToTable("webhook_entrega");
            e.HasKey(x => x.Id);
            e.Property(x => x.Evento).IsRequired().HasMaxLength(100);
            e.Property(x => x.Payload).IsRequired();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.UltimoErro).HasMaxLength(1000);

            e.HasOne(x => x.Assinatura)
             .WithMany(a => a.Entregas)
             .HasForeignKey(x => x.AssinaturaId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Pedido)
             .WithMany(p => p.WebhookEntregas)
             .HasForeignKey(x => x.PedidoId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.Status, x.ProximaTentativaEm });
        }
    }
}
