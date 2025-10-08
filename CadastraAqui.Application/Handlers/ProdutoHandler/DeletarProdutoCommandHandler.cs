using AutoMapper;
using CadastraAqui.Application.Commands.ProdutoCommands;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using MediatR;

namespace CadastraAqui.Application.Handlers.ProdutoHandler
{
    public class DeletarProdutoCommandHandler : IRequestHandler<DeletarCommand, bool>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public DeletarProdutoCommandHandler(IProdutoRepository produtoRepository, IMapper mapper)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(DeletarCommand request, CancellationToken cancellationToken)
        {
            var result = await _produtoRepository.RemoverAsync(request.Id);

            return result;
        }
    }
}
