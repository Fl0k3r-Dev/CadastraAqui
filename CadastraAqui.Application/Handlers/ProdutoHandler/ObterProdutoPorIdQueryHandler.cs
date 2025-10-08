using AutoMapper;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using MediatR;

namespace CadastraAqui.Application.Handlers.ProdutoHandler
{
    public class ObterProdutoPorIdQueryHandler : IRequestHandler<ObterPorIdQuery, ProdutoViewModel>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public ObterProdutoPorIdQueryHandler(IProdutoRepository produtoRepository, IMapper mapper)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
        }

        public async Task<ProdutoViewModel> Handle(ObterPorIdQuery request, CancellationToken cancellationToken)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(request.Id);

            return _mapper.Map<ProdutoViewModel>(produto);
        }
    }
}
