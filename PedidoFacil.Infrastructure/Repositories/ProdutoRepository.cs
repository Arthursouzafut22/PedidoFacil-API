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
        public async Task<Produto?> Atualizar(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<Produto?> AtualizarDisponibilidade(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
            return await BuscarProdutoPorId(produto.Id);
        }

        public async Task<Produto?> BuscarProdutoPorId(Guid? id)
        {
            return await _context.Produtos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ListaPaginada<Produto>> BuscarProdutos(
            int pagina, int tamanho, Guid? categoriaId = null, string? busca = null)
        {
            if (pagina < 1) pagina = 1;
            if (tamanho < 1) tamanho = 10;
            if (tamanho > 100) tamanho = 100;

            var consulta = _context.Produtos.Include(p => p.Categoria).AsNoTracking();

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
            return await BuscarProdutoPorId(produto.Id);
        }

        public async Task Deletar(Produto produto)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }
    }
}
