using Microsoft.EntityFrameworkCore;

namespace PedidoFacil.Domain.Models
{
    public class ListaPaginada<T>
    {
        public List<T> Itens { get; }
        public int NumeroPagina { get; }
        public int TamanhoPagina { get; }
        public int TotalRegistros { get; }
        public int TotalPaginas => (int)Math.Ceiling(TotalRegistros / (double)TamanhoPagina);
        public bool TemAnterior => NumeroPagina > 1;
        public bool TemProxima => NumeroPagina < TotalPaginas;

        public ListaPaginada(List<T> data, int totalRegistros, int numeroPagina, int tamanhoPagina)
        {
            Itens = data;
            TotalRegistros = totalRegistros;
            NumeroPagina = numeroPagina;
            TamanhoPagina = tamanhoPagina;
        }

        public static async Task<ListaPaginada<T>> CriarAsync(
        IQueryable<T> origem, int numeroPagina, int tamanhoPagina)
        {
            var totalRegistros = await origem.CountAsync();

            var itens = await origem
                .Skip((numeroPagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();

            return new ListaPaginada<T>(itens, totalRegistros, numeroPagina, tamanhoPagina);
        }

        public ListaPaginada<TDestino> Mapear<TDestino>(Func<T, TDestino> conversor)
        {
            var itensConvertidos = Itens.Select(conversor).ToList();
            return new ListaPaginada<TDestino>(itensConvertidos, TotalRegistros, NumeroPagina, TamanhoPagina);
        }
    }
}
