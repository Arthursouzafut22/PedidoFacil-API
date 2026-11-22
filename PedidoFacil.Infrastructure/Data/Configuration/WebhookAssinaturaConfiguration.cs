using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data.Configuration
{
    public class WebhookAssinaturaConfiguration : IEntityTypeConfiguration<WebhookAssinatura>
    {
        public void Configure(EntityTypeBuilder<WebhookAssinatura> e)
        {
            e.ToTable("webhook_assinatura");
            e.HasKey(x => x.Id);
            e.Property(x => x.Url).IsRequired().HasMaxLength(500);
            e.Property(x => x.Segredo).IsRequired().HasMaxLength(200);
            e.Property(x => x.Eventos).IsRequired().HasMaxLength(500);
        }
    }
}
