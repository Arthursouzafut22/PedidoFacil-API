using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data.Configuration
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> e)
        {
            e.ToTable("refresh_token");
            e.HasKey(x => x.Id);
            e.Property(x => x.Token).IsRequired().HasMaxLength(500);
            e.Property(x => x.DataExpiracao).IsRequired();
            e.Property(x => x.EstaRevogado).IsRequired();
            e.HasIndex(x => x.Token).IsUnique();

            e.HasOne<Usuario>().WithMany()
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
