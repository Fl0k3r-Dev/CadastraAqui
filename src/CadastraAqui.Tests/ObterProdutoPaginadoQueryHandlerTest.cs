using AutoMapper;
using CadastraAqui.Application.Handlers.ProdutoHandler;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Application.ViewModels;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace CadastraAqui.Tests
{

    public class ObterProdutoPaginadoQueryHandlerTests
    {
        private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
        private readonly IMapper _mapper;

        public ObterProdutoPaginadoQueryHandlerTests()
        {
            _produtoRepositoryMock = new Mock<IProdutoRepository>();

            var mapperMock = new Mock<IMapper>();
            mapperMock
                .Setup(m => m.Map<ProdutoViewModel>(It.IsAny<Produto>()))
                .Returns((Produto p) => new ProdutoViewModel
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    QuantidadeEstoque = p.QuantidadeEstoque
                });

            _mapper = mapperMock.Object;
        }

        [Fact]
        public async Task Handle_DeveRetornarProdutosPaginados()
        {
            // Arrange
            var produtosFake = new List<Produto>
            {
                new Produto { Id = Guid.NewGuid(), Nome = "Produto 1", Preco = 10, QuantidadeEstoque = 5 },
                new Produto { Id = Guid.NewGuid(), Nome = "Produto 2", Preco = 20, QuantidadeEstoque = 3 }
            };

            var pagedFake = new PagedResult<Produto>(
                produtosFake,
                total: produtosFake.Count,
                paginaAtual: 1,
                tamanhoPagina: 10
            );

            _produtoRepositoryMock
                .Setup(r => r.ObterPaginadoAsync(
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<decimal?>(),
                    It.IsAny<decimal?>()))
                .ReturnsAsync(pagedFake);

            var handler = new ObterProdutoPaginadoQueryHandler(_produtoRepositoryMock.Object, _mapper);

            var query = new ObterPaginadoQuery
            {
                Busca = "",
                Pagina = 1,
                TamanhoPagina = 10
            };

            // Act
            var resultado = await handler.Handle(query, CancellationToken.None);
            var itensLista = resultado.Itens.ToList();
            // Assert
            itensLista.Should().HaveCount(2);
            resultado.Total.Should().Be(2);
            itensLista[0].Nome.Should().Be("Produto 1");
            itensLista[1].Nome.Should().Be("Produto 2");
        }
    }
}
