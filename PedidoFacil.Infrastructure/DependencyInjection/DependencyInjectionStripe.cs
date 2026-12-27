using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PedidoFacil.Application.Interfaces.Pagamentos;
using PedidoFacil.Application.Services.Pagamento;
using PedidoFacil.Infrastructure.Configuracao;
using PedidoFacil.Infrastructure.Services;

namespace PedidoFacil.Infrastructure.DependencyInjection
{
    public static class DependencyInjectionStripe
    {
        public static IServiceCollection AddStripe(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<StripeSettings>(configuration.GetSection("Stripe"));
            services.AddScoped<IPagamentoGateway, StripePagamentoGateway>(); 
            services.AddScoped<IPagamentoService, PagamentoService>(); 

            return services;
        }
    }
}
