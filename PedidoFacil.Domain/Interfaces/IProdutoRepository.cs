using PedidoFacil.Domain.Models;
using System.Collections;

namespace PedidoFacil.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Task<ListaPaginada<Produto>> BuscarProdutos(
            int pagina, int tamanho, Guid? categoriaId = null, string? busca = null);
        Task<Produto?> BuscarProdutoPorId(Guid? id);
        Task<Produto?> Cadastrar(Produto produto);
        Task<Produto?> Atualizar(Produto produto);
        Task<Produto?> AtualizarDisponibilidade(Produto produto);
        Task<IEnumerable<Produto>> BuscarVariosProdutosPorId(List<Guid> arrId);
        Task Deletar(Produto produto);
    }
}
