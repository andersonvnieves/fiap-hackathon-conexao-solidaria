using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UsuarioService.Domain.UnitTests.ValueObjects
{
    public sealed class EmailTests
    {
        [Theory]
        [InlineData("usuario@dominio.com")]
        [InlineData("nome.sobrenome@empresa.com.br")]
        [InlineData("user+tag@sub.domain.org")]
        public void Criar_QuandoEmailEhValido_DeveRetornarSucesso(string emailValido)
        {
            // Arrange
            var valor = emailValido;

            // Act
            var resultado = Email.Criar(valor);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(emailValido, resultado.Valor.Valor);
        }

        [Fact]
        public void Criar_QuandoEmailTemExatamente254Caracteres_DeveRetornarSucesso()
        {
            // Arrange
            var sufixo = "@exemplo.com";
            var parteLocal = new string('a', 254 - sufixo.Length);
            var emailNoLimite = $"{parteLocal}{sufixo}";

            // Act
            var resultado = Email.Criar(emailNoLimite);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(emailNoLimite, resultado.Valor.Valor);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_QuandoEmailEhNuloOuVazio_DeveRetornarFalha(string? emailInvalido)
        {
            // Arrange
            var valor = emailInvalido!;

            // Act
            var resultado = Email.Criar(valor);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Email é Obrigatório");
        }

        [Fact]
        public void Criar_QuandoEmailExcede254Caracteres_DeveRetornarFalha()
        {
            // Arrange
            var sufixo = "@exemplo.com";
            var parteLocal = new string('a', 255 - sufixo.Length);
            var emailLongo = $"{parteLocal}{sufixo}";

            // Act
            var resultado = Email.Criar(emailLongo);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Email pode conter no máximo 254 caracteres.");
        }

        [Theory]
        [InlineData("email-invalido")]
        [InlineData("usuario@")]
        [InlineData("@dominio.com")]
        [InlineData("usuario@@dominio.com")]
        public void Criar_QuandoEmailTemFormatoInvalido_DeveRetornarFalha(string emailFormatoInvalido)
        {
            // Arrange
            var valor = emailFormatoInvalido;

            // Act
            var resultado = Email.Criar(valor);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Email com formato inválido.");
        }

        [Fact]
        public void Criar_QuandoEmailExcede254CaracteresEFormatoInvalido_DeveRetornarAmbosOsErros()
        {
            // Arrange
            var emailLongoEInvalido = new string('a', 255);

            // Act
            var resultado = Email.Criar(emailLongoEInvalido);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Equal(2, resultado.Erros.Count);
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Email pode conter no máximo 254 caracteres.");
            Assert.Contains(resultado.Erros, e => e.Mensagem == "Email com formato inválido.");
        }

        [Fact]
        public void Igualdade_QuandoDoisEmailsTemMesmoValor_DevemSerIguais()
        {
            // Arrange
            var email1 = Email.Criar("usuario@dominio.com").Valor;
            var email2 = Email.Criar("usuario@dominio.com").Valor;

            // Act
            var saoIguais = email1 == email2;

            // Assert
            Assert.True(saoIguais);
            Assert.Equal(email1, email2);
        }
    }
}
