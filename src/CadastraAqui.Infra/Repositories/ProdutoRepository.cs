using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using CadastraAqui.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace CadastraAqui.Infra.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly MyDbContext _context;

        public ProdutoRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Produto>> ObterPaginadoAsync(string? busca, int pagina, int tamanhoPagina, string? ordenarPor, bool ordemDescendente, decimal? precoMinimo, decimal? precoMaximo)
        {
            var query = _context.Produtos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
                query = query.Where(p => p.Nome.Contains(busca));

            if (precoMinimo.HasValue)
                query = query.Where(p => p.Preco >= precoMinimo.Value);

            if (precoMaximo.HasValue)
                query = query.Where(p => p.Preco <= precoMaximo.Value);

            if (!string.IsNullOrWhiteSpace(ordenarPor))
            {
                query = ordenarPor.ToLower() switch
                {
                    "nome" => ordemDescendente ? query.OrderByDescending(p => p.Nome) : query.OrderBy(p => p.Nome),
                    "preco" => ordemDescendente ? query.OrderByDescending(p => p.Preco) : query.OrderBy(p => p.Preco),
                    _ => query
                };
            }

            var total = await query.CountAsync();

            var items = await query
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();

            return new PagedResult<Produto>
            {
                Itens = items,
                Total = total,
                PaginaAtual = pagina,
                TamanhoPagina = tamanhoPagina
            };
        }

        public async Task<Produto> ObterPorIdAsync(Guid id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                throw new KeyNotFoundException($"Produto com ID {id} não encontrado.");
            return produto;
        }

        public async Task<Produto> AdicionarAsync(Produto produto)
        {
            produto.DataCriacao = DateTime.UtcNow;
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<Produto> AtualizarAsync(Produto produto)
        {
            var existente = await _context.Produtos.FindAsync(produto.Id);
            if (existente == null)
                throw new KeyNotFoundException($"Produto com ID {produto.Id} não encontrado.");

            existente.Nome = produto.Nome;
            existente.Preco = produto.Preco;
            existente.Descricao = produto.Descricao;
            existente.QuantidadeEstoque = produto.QuantidadeEstoque;
            existente.DataAtualizacao = DateTime.UtcNow;

            _context.Produtos.Update(existente);
            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> RemoverAsync(Guid id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return false;

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
