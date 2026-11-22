using Microsoft.EntityFrameworkCore;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Data;

namespace PedidoFacil.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;
        public ProdutoRepository(AppDbContext context) => _context = context;
        public Task<Produto?> Atualizar(Produto produto)
        {
            throw new NotImplementedException();
        }

        public Task<Produto?> BuscarProdutoPorId(Guid? id)
        {
            throw new NotImplementedException();
        }

        public async Task<ListaPaginada<Produto>> BuscarProdutos(
            int pagina, int tamanho, Guid? categoriaId = null, string? busca = null)
        {
            if (pagina < 1) pagina = 1;
            if (tamanho < 1) tamanho = 10;
            if (tamanho > 100) tamanho = 100;

            var consulta = _context.Produtos.Include(x => x.Categoria).AsNoTracking();

            if (categoriaId.HasValue)
                consulta = consulta.Where(p => p.CategoriaId == categoriaId);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(p => p.Nome.Contains(busca));

            consulta = consulta.OrderBy(p => p.DataCriacao);

            return await ListaPaginada<Produto>.CriarAsync(consulta, pagina, tamanho);
        }

        public async Task<Produto?> Cadastrar(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public Task Deletar(Produto produto)
        {
            throw new NotImplementedException();
        }
    }
}
