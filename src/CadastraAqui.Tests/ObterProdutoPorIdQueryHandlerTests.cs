using AutoMapper;
using CadastraAqui.Application.Handlers.ProdutoHandler;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Domain.Entities;
using CadastraAqui.Domain.Repositories;
using Moq;

namespace CadastraAqui.Tests
{
    public class ObterProdutoPorIdQueryHandlerTests
    {
        private readonly Mock<IProdutoRepository> _produtoRepositoryMock;
        private readonly IMapper _mapper;

        public ObterProdutoPorIdQueryHandlerTests()
        {
            _produtoRepositoryMock = new Mock<IProdutoRepository>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Produto, ProdutoViewModel>();
            });
            _mapper = config.CreateMapper();
        }

        [Fact]
        public async Task Handle_DeveRetornarProdutoPorId()
        {
            // Arrange
            var produtoId = Guid.NewGuid();
            var produtoFake = new Produto
            {
                Id = produtoId,
                Nome = "Produto Teste",
                Preco = 50,
                QuantidadeEstoque = 10
            };

            _produtoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(produtoId))
                .ReturnsAsync(produtoFake);

            var handler = new ObterProdutoPorIdQueryHandler(_produtoRepositoryMock.Object, _mapper);
            var query = new ObterPorIdQuery { Id = produtoId };

            // Act
            var resultado = await handler.Handle(query, CancellationToken.None);

            // Assert
            resultado.Should().NotBeNull();
            resultado.Id.Should().Be(produtoId);
            resultado.Nome.Should().Be("Produto Teste");
            resultado.Preco.Should().Be(50);
            resultado.QuantidadeEstoque.Should().Be(10);
        }

        [Fact]
        public async Task Handle_ProdutoNaoEncontrado_DeveRetornarNulo()
        {
            // Arrange
            var produtoId = Guid.NewGuid();

            _produtoRepositoryMock
                .Setup(r => r.ObterPorIdAsync(produtoId))
                .ReturnsAsync((Produto)null);

            var handler = new ObterProdutoPorIdQueryHandler(_produtoRepositoryMock.Object, _mapper);
            var query = new ObterPorIdQuery { Id = produtoId };

            // Act
            var resultado = await handler.Handle(query, CancellationToken.None);

            // Assert
            resultado.Should().BeNull();
        }
    }
}
