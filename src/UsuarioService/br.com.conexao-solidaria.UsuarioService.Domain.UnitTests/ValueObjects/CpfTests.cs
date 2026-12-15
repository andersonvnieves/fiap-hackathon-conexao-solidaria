using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UsuarioService.Domain.UnitTests.ValueObjects
{
    public sealed class CpfTests
    {
        [Theory]
        [InlineData("52998224725")]
        [InlineData("12345678909")]
        public void Criar_QuandoCpfEhValido_DeveRetornarSucesso(string numeroValido)
        {
            // Arrange
            var numero = numeroValido;

            // Act
            var resultado = Cpf.Criar(numero);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(numeroValido, resultado.Valor.Numero);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_QuandoCpfEhNuloOuVazio_DeveRetornarFalha(string? numeroInvalido)
        {
            // Arrange
            var numero = numeroInvalido!;

            // Act
            var resultado = Cpf.Criar(numero);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "CPF é Obrigatório");
        }

        [Theory]
        [InlineData("5299822472a")]
        [InlineData("abcdefghijk")]
        [InlineData("529.982.247-25")]
        public void Criar_QuandoCpfContemCaracteresNaoNumericos_DeveRetornarFalha(string numeroComLetrasOuMascara)
        {
            // Arrange
            var numero = numeroComLetrasOuMascara;

            // Act
            var resultado = Cpf.Criar(numero);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "CPF deve conter apenas números.");
        }

        [Fact]
        public void Criar_QuandoCpfTemMaisDe11Digitos_DeveRetornarFalha()
        {
            // Arrange
            var numero = "529982247251";

            // Act
            var resultado = Cpf.Criar(numero);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "CPF com tamanho inválido.");
        }

        [Theory]
        [InlineData("1")]
        [InlineData("123")]
        [InlineData("1234567890")]
        public void Criar_QuandoCpfTemMenosDe11Digitos_DeveRetornarFalha(string numeroCurto)
        {
            // Arrange
            var numero = numeroCurto;

            // Act
            var resultado = Cpf.Criar(numero);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "CPF com tamanho inválido.");
        }

        [Theory]
        [InlineData("52998224705")]
        [InlineData("52998224720")]
        [InlineData("12345678900")]
        public void Criar_QuandoDigitosVerificadoresSaoInvalidos_DeveRetornarFalha(string numeroComDigitoInvalido)
        {
            // Arrange
            var numero = numeroComDigitoInvalido;

            // Act
            var resultado = Cpf.Criar(numero);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Número de CPF inválido.");
        }

        [Fact]
        public void Igualdade_QuandoDoisCpfsTemMesmoNumero_DevemSerIguais()
        {
            // Arrange
            var cpf1 = Cpf.Criar("52998224725").Valor;
            var cpf2 = Cpf.Criar("52998224725").Valor;

            // Act
            var saoIguais = cpf1 == cpf2;

            // Assert
            Assert.True(saoIguais);
            Assert.Equal(cpf1, cpf2);
        }
    }
}
