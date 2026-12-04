using PedidoFacil.Domain.Models;

namespace PedidoFacil.Domain.Interfaces
{
    public interface ICardapioRepository
    {
        Task<IEnumerable<Categoria>> ObterCategoriasComProdutosAsync();
    }
}
