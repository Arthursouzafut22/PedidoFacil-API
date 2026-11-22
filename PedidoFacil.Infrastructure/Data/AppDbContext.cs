using Microsoft.EntityFrameworkCore;
using PedidoFacil.Domain.Models;

namespace PedidoFacil.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Produto> Produtos => Set<Produto>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();
        public DbSet<WebhookAssinatura> WebhookAssinaturas => Set<WebhookAssinatura>();
        public DbSet<WebhookEntrega> WebhookEntregas => Set<WebhookEntrega>();
        public DbSet<RefreshToken> RefreshToken => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}