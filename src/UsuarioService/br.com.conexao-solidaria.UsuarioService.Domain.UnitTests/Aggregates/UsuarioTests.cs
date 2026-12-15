using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;

namespace br.com.conexao_solidaria.UsuarioService.Domain.UnitTests.Aggregates
{
    public sealed class UsuarioTests
    {
        private static Nome CriarNomeValido() => Nome.Criar("Ana", "Oliveira").Valor!;
        private static Email CriarEmailValido() => Email.Criar("ana.oliveira@exemplo.com").Valor!;
        private static Cpf CriarCpfValido() => Cpf.Criar("52998224725").Valor!;

        [Fact]
        public void Criar_QuandoDadosSaoValidos_DeveRetornarSucessoComPropriedadesPreenchidas()
        {
            // Arrange
            var nome = CriarNomeValido();
            var email = CriarEmailValido();
            var cpf = CriarCpfValido();
            var identityId = Guid.NewGuid().ToString();
            var role = PerfilContaUsuario.Doador;
            var antesDaCriacao = DateTime.Now;

            // Act
            var resultado = Usuario.Criar(
                nome,
                email,
                cpf,
                identityId,
                role);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.NotNull(resultado.Valor);
            Assert.NotEqual(Guid.Empty, resultado.Valor.Id);
            Assert.Equal(nome, resultado.Valor.Nome);
            Assert.Equal(email, resultado.Valor.Email);
            Assert.Equal(cpf, resultado.Valor.Cpf);
            Assert.Equal(StatusContaUsuario.Ativo, resultado.Valor.Status);
            Assert.Equal(identityId, resultado.Valor.IdentityId);
            Assert.NotNull(resultado.Valor.DataCriacao);
            Assert.InRange(resultado.Valor.DataCriacao.Value, antesDaCriacao.AddSeconds(-1), DateTime.Now.AddSeconds(1));
            Assert.Equal(role, resultado.Valor.PerfilContaUsuario);
        }

        [Fact]
        public void Criar_QuandoIdentityIdEhNulo_DeveRetornarSucessoComIdentityIdVazio()
        {
            // Arrange
            var nome = CriarNomeValido();
            var email = CriarEmailValido();
            var cpf = CriarCpfValido();

            // Act
            var resultado = Usuario.Criar(
                nome,
                email,
                cpf,
                null,
                PerfilContaUsuario.Doador);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(string.Empty, resultado.Valor.IdentityId);
            Assert.Equal(StatusContaUsuario.Ativo, resultado.Valor.Status);
        }

        [Theory]
        [InlineData(PerfilContaUsuario.Gestor)]
        [InlineData(PerfilContaUsuario.Doador)]
        public void Criar_ComDiferentesPerfis_DevePreservarPerfilEAtivarConta(PerfilContaUsuario roleEsperada)
        {
            // Arrange
            var nome = Nome.Criar("Carlos", "Santos").Valor!;
            var email = Email.Criar("carlos.santos@exemplo.com").Valor!;
            var cpf = Cpf.Criar("12345678909").Valor!;
            var identityId = Guid.NewGuid().ToString();

            // Act
            var resultado = Usuario.Criar(
                nome,
                email,
                cpf,
                identityId,
                roleEsperada);

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.NotNull(resultado.Valor);
            Assert.Equal(StatusContaUsuario.Ativo, resultado.Valor.Status);
            Assert.Equal(roleEsperada, resultado.Valor.PerfilContaUsuario);
        }

        [Fact]
        public void Criar_QuandoNomeEmailECpfSaoNulos_DeveRetornarFalhaComTodosOsErros()
        {
            // Arrange
            Nome nome = null!;
            Email email = null!;
            Cpf cpf = null!;

            // Act
            var resultado = Usuario.Criar(
                nome,
                email,
                cpf,
                null,
                PerfilContaUsuario.Doador);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Equal(3, resultado.Erros.Count);
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Nome" && e.Mensagem == "Nome não pode ser nulo.");
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Email" && e.Mensagem == "Email não pode ser nulo.");
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Cpf" && e.Mensagem == "Cpf não pode ser nulo.");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("auth0|usuario-123")]
        [InlineData("guid-invalido")]
        public void Criar_QuandoIdentityIdNaoEhGuidValido_DeveRetornarFalha(string identityIdInvalido)
        {
            // Arrange
            var nome = CriarNomeValido();
            var email = CriarEmailValido();
            var cpf = CriarCpfValido();

            // Act
            var resultado = Usuario.Criar(
                nome,
                email,
                cpf,
                identityIdInvalido,
                PerfilContaUsuario.Doador);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Null(resultado.Valor);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.IdentityId" && e.Mensagem == "O IdentityId não é válido.");
        }

        [Fact]
        public void AtribuirIdentityId_QuandoIdentityIdAindaNaoFoiAtribuidoEEhGuidValido_DeveAtribuirComTrim()
        {
            // Arrange
            var usuario = Usuario.Criar(
                CriarNomeValido(),
                CriarEmailValido(),
                CriarCpfValido(),
                null,
                PerfilContaUsuario.Doador).Valor!;
            var guid = Guid.NewGuid().ToString();

            // Act
            var resultado = usuario.AtribuirIdentityId($"  {guid}  ");

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Same(usuario, resultado.Valor);
            Assert.Equal(guid, usuario.IdentityId);
        }

        [Fact]
        public void AtribuirIdentityId_QuandoIdentityIdJaFoiAtribuido_DeveRetornarFalha()
        {
            // Arrange
            var identityOriginal = Guid.NewGuid().ToString();
            var usuario = Usuario.Criar(
                CriarNomeValido(),
                CriarEmailValido(),
                CriarCpfValido(),
                identityOriginal,
                PerfilContaUsuario.Doador).Valor!;

            // Act
            var resultado = usuario.AtribuirIdentityId(Guid.NewGuid().ToString());

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e =>
                e.Codigo == "Usuario.IdentityId" &&
                e.Mensagem == "O IdentityId já foi atribuído a este usuário e não pode ser alterado.");
            Assert.Equal(identityOriginal, usuario.IdentityId);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void AtribuirIdentityId_QuandoIdentityIdEhNuloOuVazio_DeveRetornarFalha(string? identityIdVazio)
        {
            // Arrange
            var usuario = Usuario.Criar(
                CriarNomeValido(),
                CriarEmailValido(),
                CriarCpfValido(),
                null,
                PerfilContaUsuario.Doador).Valor!;

            // Act
            var resultado = usuario.AtribuirIdentityId(identityIdVazio!);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Equal(2, resultado.Erros.Count);
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.IdentityId" && e.Mensagem == "O IdentityId informado não pode ser vazio.");
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.IdentityId" && e.Mensagem == "O IdentityId não é válido.");
            Assert.Equal(string.Empty, usuario.IdentityId);
        }

        [Fact]
        public void AtribuirIdentityId_QuandoIdentityIdTemFormatoInvalido_DeveRetornarFalha()
        {
            // Arrange
            var usuario = Usuario.Criar(
                CriarNomeValido(),
                CriarEmailValido(),
                CriarCpfValido(),
                null,
                PerfilContaUsuario.Doador).Valor!;

            // Act
            var resultado = usuario.AtribuirIdentityId("nao-eh-guid");

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.IdentityId" && e.Mensagem == "O IdentityId não é válido.");
        }

        [Fact]
        public void ValidarUsuarioId_QuandoGuidEhValido_DeveRetornarSucessoComGuid()
        {
            // Arrange
            var guidEsperado = Guid.NewGuid();

            // Act
            var resultado = Usuario.ValidarUsuarioId(guidEsperado.ToString());

            // Assert
            Assert.True(resultado.EhSucesso);
            Assert.Empty(resultado.Erros);
            Assert.Equal(guidEsperado, resultado.Valor);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ValidarUsuarioId_QuandoUsuarioIdEhNuloOuVazio_DeveRetornarFalha(string? usuarioIdInvalido)
        {
            // Arrange
            var usuarioId = usuarioIdInvalido!;

            // Act
            var resultado = Usuario.ValidarUsuarioId(usuarioId);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Equal(2, resultado.Erros.Count);
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Id" && e.Mensagem == "Nenhum UsuarioId informado.");
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Id" && e.Mensagem == "O UsuarioId não é válido.");
        }

        [Fact]
        public void ValidarUsuarioId_QuandoUsuarioIdNaoEhGuidValido_DeveRetornarFalha()
        {
            // Arrange
            var usuarioId = "id-invalido";

            // Act
            var resultado = Usuario.ValidarUsuarioId(usuarioId);

            // Assert
            Assert.False(resultado.EhSucesso);
            Assert.Single(resultado.Erros);
            Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Id" && e.Mensagem == "O UsuarioId não é válido.");
        }
    }
}
