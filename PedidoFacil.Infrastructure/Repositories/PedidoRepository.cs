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

        public async Task<ListaPaginada<Pedido>> BuscarTodosMeusPedidos(int pagina, int tamanho, Guid usuarioId)
        {
            if (pagina < 1) pagina = 1;
            if (tamanho < 1) tamanho = 10;
            if (tamanho > 100) tamanho = 100;

            var consulta = context.Pedidos.Include(p => p.Itens)
                .Where(x => x.ClienteId == usuarioId).AsNoTracking();

            consulta = consulta.OrderBy(p => p.DataCriacao);
            return await ListaPaginada<Pedido>.CriarAsync(consulta, pagina, tamanho);
        }

        public async Task<Pedido?> BuscarPedidoPorId(Guid? id)
        {
            var pedido = await context.Pedidos
                .Include(x => x.Itens)
                .FirstOrDefaultAsync(x => x.Id == id);

            return pedido;
        }

        public async Task<Pedido?> CancelarPedidoPorId(Pedido pedido)
        {
            context.Pedidos.Update(pedido);
            await context.SaveChangesAsync();
            return pedido;
        }

        //public async Task Teste(Guid id)
        //{
        //    var pedido = await context.Pedidos.FirstOrDefaultAsync(x => x.Id == id);
        //    pedido.Cancelar();
        //}



    }
}
