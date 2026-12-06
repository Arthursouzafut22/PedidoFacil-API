using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Data;

namespace PedidoFacil.Infrastructure.Repositories
{
    public class PedidoRepository(AppDbContext context) : IPedidoRepository
    {
        public async Task<Pedido> Criar(Pedido pedido)
        {
            await context.Pedidos.AddAsync(pedido);
            await context.SaveChangesAsync();
            return pedido;
        }
    }
}
