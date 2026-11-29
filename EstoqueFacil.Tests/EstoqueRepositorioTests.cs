
using EstoqueFacil;
using Xunit;

namespace EstoqueFacil.Tests
{
    public class EstoqueRepositorioTests
    {
        [Fact]
        public void Remover_ProdutoExistente_DeveRetornarTrue()
        {
            // Arrange
            var repositorio = new EstoqueRepositorio();

            var produto = new Produto
            {
                Id = 1,
                Nome = "Mouse",
                Quantidade = 10,
                Preco = 50
            };

            repositorio.Adicionar(produto);

            // Act
            bool resultado = repositorio.Remover(1);

            // Assert
            Assert.True(resultado);
            Assert.Null(repositorio.BuscarPorId(1));
        }

        [Fact]
        public void Remover_ProdutoInexistente_DeveRetornarFalse()
        {
            // Arrange
            var repositorio = new EstoqueRepositorio();

            // Act
            bool resultado = repositorio.Remover(99);

            // Assert
            Assert.False(resultado);
        }
    }
}
