using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PedidoFacil.Application.Interfaces.Storage;
using PedidoFacil.Infrastructure.Services;
using PedidoFacil.Infrastructure.Settings;

namespace PedidoFacil.Infrastructure.DependencyInjection
{
    public static class DependencyInjectionStorage
    {
        public static IServiceCollection AddInfrastructureStorage(
        this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<SupabaseSettings>(configuration.GetSection("Supabase"));

            services.AddHttpClient<ISupabaseStorageService, SupabaseStorageService>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<SupabaseSettings>>().Value;
                client.BaseAddress = new Uri(settings.Url + "/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            return services;
        }
    }
}
