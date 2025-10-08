using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using MediatR;

namespace CadastraAqui.Application.Queries.ProdutoQuery
{
    public class ObterPorIdQuery : IRequest<ProdutoViewModel>
    {
        public ObterPorIdQuery(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; }
    }
}
