using Microsoft.EntityFrameworkCore;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Data;

namespace PedidoFacil.Infrastructure.Repositories
{
    public class UsuarioRepository(AppDbContext context) : IUsuarioRepository
    {
        public async Task<Usuario> Criar(Usuario usuario)
        {
            await context.AddAsync(usuario);
            await context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> Atualizar(Usuario usuario)
        {
            context.Usuarios.Update(usuario);
            await context.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> EmailJaExiste(string email) =>
           await context.Usuarios.AnyAsync(c => c.Email == email);

        public async Task<Usuario?> EncontrarUsuarioPorEmail(string email) =>
            await context.Usuarios.FirstOrDefaultAsync(c => c.Email == email);

        public async Task<Usuario?> EncontrarUsuarioPorId(Guid id) =>
            await context.Usuarios.FirstOrDefaultAsync(c => c.Id == id);
    }
}
