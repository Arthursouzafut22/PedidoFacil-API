using Microsoft.EntityFrameworkCore;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Data;

namespace PedidoFacil.Infrastructure.Repositories
{
    public class CardapioRepository(AppDbContext context) : ICardapioRepository
    {
        public async Task<IEnumerable<Categoria>> ObterCategoriasComProdutosAsync()
        {
            var cardapio = await context.Categorias
                  .Include(x => x.Produtos)
                  .OrderBy(x => x.Ordem)
                  .ToListAsync();

            return cardapio;
        }
    }
}
