using CadastraAqui.Domain.Entities;

namespace CadastraAqui.Domain.Repositories
{
    public interface IProdutoRepository
    {
        Task<PagedResult<Produto>> ObterPaginadoAsync(string? busca, int pagina, int tamanhoPagina, string? ordenarPor, bool ordemDescendente, decimal? precoMinimo, decimal? precoMaximo);
        Task<Produto> ObterPorIdAsync(Guid id);
        Task<Produto> AdicionarAsync(Produto produto);
        Task<Produto> AtualizarAsync(Produto produto);
        Task<bool> RemoverAsync(Guid id);
    }
}
