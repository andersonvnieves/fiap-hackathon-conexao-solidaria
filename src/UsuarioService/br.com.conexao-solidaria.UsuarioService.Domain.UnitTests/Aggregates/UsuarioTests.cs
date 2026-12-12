using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UsuarioService.Domain.UnitTests.Aggregates
{
    public sealed class UsuarioTests
    {
        [Fact]
        public void Criar_QuandoDadosSaoValidos_DeveRetornarSucessoComPropriedadesPreenchidas()
        {
            // Arrange
            var id = Guid.NewGuid();
            var nome = Nome.Criar("Ana", "Oliveira").Valor!;
            var email = Email.Criar("ana.oliveira@exemplo.com").Valor!;
            var cpf = Cpf.Criar("52998224725").Valor!;
            var status = StatusContaUsuario.Ativo;
            var identityId = "auth0|usuario-123";
            var dataCriacao = new DateTime(2026, 12, 9, 10, 30, 0, DateTimeKind.Utc);
            var role = PerfilContaUsuario.Doador;

            // Act
            var resultado = Usuario.Criar(
                id,
                nome,
                email,
                cpf,
                status,
                identityId,
                dataCriacao,
                role);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(id, resultado.Valor.Id);
            Assert.Equal(nome, resultado.Valor.Nome);
            Assert.Equal(email, resultado.Valor.Email);
            Assert.Equal(cpf, resultado.Valor.Cpf);
            Assert.Equal(status, resultado.Valor.StatusContaUsuario);
            Assert.Equal(identityId, resultado.Valor.IdentityId);
            Assert.Equal(dataCriacao, resultado.Valor.DataCriacao);
            Assert.Equal(role, resultado.Valor.PerfilContaUsuario);
        }

        [Theory]
        [InlineData(StatusContaUsuario.Ativo, PerfilContaUsuario.Gestor)]
        [InlineData(StatusContaUsuario.Ativo, PerfilContaUsuario.Doador)]
        [InlineData(StatusContaUsuario.Inativo, PerfilContaUsuario.Gestor)]
        [InlineData(StatusContaUsuario.Inativo, PerfilContaUsuario.Doador)]
        public void Criar_ComDiferentesStatusERoles_DevePreservarValoresInformados(
            StatusContaUsuario statusEsperado,
            PerfilContaUsuario roleEsperada)
        {
            // Arrange
            var id = Guid.NewGuid();
            var nome = Nome.Criar("Carlos", "Santos").Valor!;
            var email = Email.Criar("carlos.santos@exemplo.com").Valor!;
            var cpf = Cpf.Criar("12345678909").Valor!;
            var identityId = "auth0|usuario-456";
            var dataCriacao = DateTime.UtcNow;

            // Act
            var resultado = Usuario.Criar(
                id,
                nome,
                email,
                cpf,
                statusEsperado,
                identityId,
                dataCriacao,
                roleEsperada);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(statusEsperado, resultado.Valor.StatusContaUsuario);
            Assert.Equal(roleEsperada, resultado.Valor.PerfilContaUsuario);
        }
    }
}
