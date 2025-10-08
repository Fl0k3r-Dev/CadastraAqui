using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastraAqui.Application.Commands.ProdutoCommands
{
    public class DeletarCommand : IRequest<bool>
    {
        public DeletarCommand(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; }
    }
}
