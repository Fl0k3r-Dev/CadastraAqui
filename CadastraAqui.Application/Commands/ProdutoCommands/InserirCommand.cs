using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastraAqui.Application.Commands.ProdutoCommands
{
    public class InserirCommand : IRequest<ProdutoViewModel>
    {
        public InserirCommand(string nome, string descricao, decimal preco, int quantidadeEstoque)
        {
            Id = Guid.NewGuid();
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
