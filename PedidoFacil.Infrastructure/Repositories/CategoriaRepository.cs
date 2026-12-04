using Microsoft.EntityFrameworkCore;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Data;

namespace PedidoFacil.Infrastructure.Repositories
{
    public class CategoriaRepository(AppDbContext context) : ICategoriaRepository
    {
        public async Task<Categoria?> Atualizar(Categoria categoria)
        {
            context.Categorias.Update(categoria);
            await context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria?> BuscarCategoriaPorId(Guid? id)
        {
            return await context.Categorias.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Categoria>> BuscarCategorias()
        {
            return await context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> Cadastrar(Categoria categoria)
        {
            await context.Categorias.AddAsync(categoria);
            await context.SaveChangesAsync();
            return categoria;
        }

        public async Task Deletar(Categoria categoria)
        {
            context.Categorias.Remove(categoria);
            await context.SaveChangesAsync();
        }

        public async Task<Categoria?> EncontrarCategoriaPorNome(string nome, Guid? usuarioId)
        {
            return await context.Categorias.FirstOrDefaultAsync(x =>
                x.Nome.ToLower() == nome.ToLower() &&
                x.UsuarioId == usuarioId
            );
        }

        public async Task<Categoria?> EncontrarCategoriaPorOrdem(int ordem, Guid? usuarioId)
        {
            return await context.Categorias.FirstOrDefaultAsync(x =>
                x.Ordem == ordem &&
                x.UsuarioId == usuarioId
            );
        }
    }
}
