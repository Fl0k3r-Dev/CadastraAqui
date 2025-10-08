using AutoMapper;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using MediatR;

namespace CadastraAqui.Application.Handlers.ProdutoHandler
{
    public class ObterProdutoPaginadoQueryHandler : IRequestHandler<ObterPaginadoQuery, PagedResult<ProdutoViewModel>>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public ObterProdutoPaginadoQueryHandler(IProdutoRepository produtoRepository, IMapper mapper)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<ProdutoViewModel>> Handle(ObterPaginadoQuery request, CancellationToken cancellationToken)
        {
            var produtos = await _produtoRepository.ObterPaginadoAsync(request.Busca, request.Pagina, request.TamanhoPagina, request.OrdenarPor, request.OrdemDescendente, request.PrecoMinimo, request.PrecoMaximo);
            var viewModel = produtos.Itens.Select(p => _mapper.Map<ProdutoViewModel>(p)).ToList();

            return new PagedResult<ProdutoViewModel>(
                viewModel,
                produtos.Total,
                produtos.PaginaAtual,
                produtos.TamanhoPagina
            );
        }
    }
}
