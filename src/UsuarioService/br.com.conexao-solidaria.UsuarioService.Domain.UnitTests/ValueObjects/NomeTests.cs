using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UsuarioService.Domain.UnitTests.ValueObjects
{
    public sealed class NomeTests
    {
        [Fact]
        public void Criar_QuandoPrimeiroNomeESobrenomeSaoValidos_DeveRetornarSucesso()
        {
            // Arrange
            var primeiroNome = "Maria";
            var sobrenome = "Silva";

            // Act
            var resultado = Nome.Criar(primeiroNome, sobrenome);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(primeiroNome, resultado.Valor.PrimeiroNome);
            Assert.Equal(sobrenome, resultado.Valor.Sobrenome);
            Assert.Equal("Maria Silva", resultado.Valor.NomeCompelto);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_QuandoPrimeiroNomeEhNuloOuVazio_DeveRetornarFalha(string? primeiroNomeInvalido)
        {
            // Arrange
            var primeiroNome = primeiroNomeInvalido!;
            var sobrenome = "Silva";

            // Act
            var resultado = Nome.Criar(primeiroNome, sobrenome);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Primeiro Nome é obrigatório.");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_QuandoSobrenomeEhNuloOuVazio_DeveRetornarFalha(string? sobrenomeInvalido)
        {
            // Arrange
            var primeiroNome = "Maria";
            var sobrenome = sobrenomeInvalido!;

            // Act
            var resultado = Nome.Criar(primeiroNome, sobrenome);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Sobrenome é obrigatório.");
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData("   ", "   ")]
        public void Criar_QuandoPrimeiroNomeESobrenomeSaoInvalidos_DeveRetornarAmbosOsErros(string? primeiroNomeInvalido, string? sobrenomeInvalido)
        {
            // Arrange
            var primeiroNome = primeiroNomeInvalido!;
            var sobrenome = sobrenomeInvalido!;

            // Act
            var resultado = Nome.Criar(primeiroNome, sobrenome);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Equal(2, resultado.Erros.Count);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Primeiro Nome é obrigatório.");
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Sobrenome é obrigatório.");
        }

        [Fact]
        public void Igualdade_QuandoDoisNomesTemMesmosValores_DevemSerIguais()
        {
            // Arrange
            var nome1 = Nome.Criar("Maria", "Silva").Valor;
            var nome2 = Nome.Criar("Maria", "Silva").Valor;

            // Act
            var saoIguais = nome1 == nome2;

            // Assert
            Assert.True(saoIguais);
            Assert.Equal(nome1, nome2);
        }
    }
}
