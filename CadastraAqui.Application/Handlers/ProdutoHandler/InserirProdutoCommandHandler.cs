using AutoMapper;
using CadastraAqui.Application.Commands.ProdutoCommands;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using MediatR;

namespace CadastraAqui.Application.Handlers.ProdutoHandler
{
    public class InserirProdutoCommandHandler : IRequestHandler<InserirCommand, ProdutoViewModel>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public InserirProdutoCommandHandler(IProdutoRepository produtoRepository, IMapper mapper)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
        }

        public async Task<ProdutoViewModel> Handle(InserirCommand request, CancellationToken cancellationToken)
        {
            var produto = _mapper.Map<Produto>(request);
            var produtoCriado = await _produtoRepository.AdicionarAsync(produto);

            return _mapper.Map<ProdutoViewModel>(produtoCriado);
        }
    }
}
