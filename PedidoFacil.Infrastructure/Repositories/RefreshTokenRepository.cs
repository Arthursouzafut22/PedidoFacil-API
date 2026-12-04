using Microsoft.EntityFrameworkCore;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Domain.Models;
using PedidoFacil.Infrastructure.Data;

namespace PedidoFacil.Infrastructure.Repositories
{
    public class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
    {
        public async Task Adicionar(RefreshToken refreshToken)
        {
            await context.RefreshToken.AddAsync(refreshToken);
            await context.SaveChangesAsync();
        }

        public async Task Atualizar(RefreshToken refreshToken)
        {
            context.RefreshToken.Update(refreshToken);
            await context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> ObterPorTokenAsync(string token)
        {
            return await context.RefreshToken.FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task RevogarTodosRefreshTokens(Guid usuarioId)
        {
            await context.RefreshToken
                 .Where(x => x.ClienteId == usuarioId && !x.EstaRevogado)
                 .ExecuteUpdateAsync(s => s.SetProperty(x => x.EstaRevogado, true));
        }
    }
}
