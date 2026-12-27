using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PedidoFacil.Application.Services.Categoria;
using PedidoFacil.Application.Services.Cliente;
using PedidoFacil.Application.Services.Login;
using PedidoFacil.Application.Services.Produto;
using PedidoFacil.Application.Services.Token;
using PedidoFacil.Domain.Interfaces;
using PedidoFacil.Infrastructure.Data;
using PedidoFacil.Infrastructure.Repositories;
using PedidoFacil.Application.Services.Cardapio;
using PedidoFacil.Application.Services.Pedidos;
using PedidoFacil.Application.Interfaces.Autenticacao;
using PedidoFacil.Application.Interfaces.Services;

namespace PedidoFacil.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, 
            IConfiguration configuration)
        {
            var stringConnection = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(stringConnection);
            });

            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<ICardapioRepository, CardapioRepository>();
            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IProdutoService, ProdutoService>();
            services.AddScoped<ICardapioService, CardapioService>();
            services.AddScoped<IPedidoService, PedidoService>();

            return services;
        }
    }
}
