using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PedidoFacil.Infrastructure.DependencyInjection
{
    public static class DependencyInjectionSupabase
    {
        public static IServiceCollection AddSupabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(_ =>
            {
                var url = configuration.GetValue<string>("Supabase:Url")
                    ?? throw new InvalidOperationException(
                        "A URL do Supabase não foi configurada. " +
                        "Verifique a configuração 'Supabase:Url'.");

                var key = configuration.GetValue<string>("Supabase:ServiceKey")
                    ?? throw new InvalidOperationException(
                        "A chave de serviço do Supabase não foi configurada. " +
                        "Verifique a configuração 'Supabase:ServiceKey'.");

                var client = new Supabase.Client(url, key, new Supabase.SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = false
                });

                client.InitializeAsync().Wait();

                return client;
            });

            return services;
        }
    }
}
