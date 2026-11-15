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

        public Task<IEnumerable<Produto>> BuscarProdutos()
        {
            throw new NotImplementedException();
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
