using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using MediatR;

namespace CadastraAqui.Application.Queries.ProdutoQuery
{
    public class ObterPaginadoQuery : IRequest<PagedResult<ProdutoViewModel>>
    {
        public ObterPaginadoQuery(){}

        public string? Busca { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanhoPagina { get; set; } = 10;
        public string? OrdenarPor { get; set; }
        public bool OrdemDescendente { get; set; } = false;
        public decimal? PrecoMinimo { get; set; }
        public decimal? PrecoMaximo { get; set; }
    }
}
