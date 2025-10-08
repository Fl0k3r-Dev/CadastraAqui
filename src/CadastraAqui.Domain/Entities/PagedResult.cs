using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastraAqui.Domain.Entities
{
    public class PagedResult<T>
    {
        public int Total { get; set; }
        public int PaginaAtual { get; set; }
        public int TamanhoPagina { get; set; }
        public IEnumerable<T> Itens { get; set; } = new List<T>();

        public PagedResult() { }

        public PagedResult(IEnumerable<T> itens, int total, int paginaAtual, int tamanhoPagina)
        {
            Itens = itens;
            Total = total;
            PaginaAtual = paginaAtual;
            TamanhoPagina = tamanhoPagina;
        }
    }

}
