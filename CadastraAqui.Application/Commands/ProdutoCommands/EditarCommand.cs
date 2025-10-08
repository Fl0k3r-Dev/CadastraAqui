using CadastraAqui.Application.ViewModels;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastraAqui.Application.Commands.ProdutoCommands
{
    public class EditarCommand: IRequest<ProdutoViewModel>
    {
        public EditarCommand(Guid id, string nome, string descricao, decimal preco, int quantidadeEstoque)
        {
            Id = id;
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            QuantidadeEstoque = quantidadeEstoque;
        }

        public Guid Id { get; }
        public string Nome { get; }
        public string Descricao { get; } = string.Empty;
        public decimal Preco { get; }
        public int QuantidadeEstoque { get; }
    }
}
