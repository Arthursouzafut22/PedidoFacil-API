using Microsoft.EntityFrameworkCore;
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

        public async Task<IEnumerable<Pedido>> BuscarTodosPedidos(Guid usuarioId)
        {
            var pedidos = await context.Pedidos
                .Include(x => x.Itens)
                .Where(x => x.ClienteId == usuarioId)
                .ToListAsync();

            return pedidos;
        }

        public async Task<Pedido?> BuscarPedidoPorId(Guid? id)
        {
            var pedido = await context.Pedidos
                .Include(x => x.Itens)
                .FirstOrDefaultAsync(x => x.Id == id);

            return pedido;
        }

    }
}
