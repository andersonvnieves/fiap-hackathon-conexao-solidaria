using br.com.conexao_solidaria.UsuarioService.Application.ApplicationServices;
using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;

namespace br.com.conexao_solidaria.UsuarioService.Application.UnitTests.ApplicationServices;

public sealed class UsuarioApplicationServiceTests
{
    [Fact]
    public async Task ObterUsuarioPorId_QuandoUsuarioExiste_DeveRetornarSucessoComUsuarioResponse()
    {
        // Arrange
        var usuario = Usuario.Criar(
            Nome.Criar("Ana", "Oliveira").Valor!,
            Email.Criar("ana.oliveira@exemplo.com").Valor!,
            Cpf.Criar("52998224725").Valor!,
            Guid.NewGuid().ToString(),
            PerfilContaUsuario.Doador).Valor!;

        var repository = new FakeUsuarioRepository { UsuarioParaRetornar = usuario };
        var service = new UsuarioApplicationService(repository, NullLogger<UsuarioApplicationService>.Instance);

        // Act
        var resultado = await service.ObterUsuarioPorId(usuario.Id.ToString(), CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(usuario.Id, resultado.Valor.Id);
        Assert.Equal("Ana Oliveira", resultado.Valor.Nome);
        Assert.Equal("ana.oliveira@exemplo.com", resultado.Valor.Email);
        Assert.Equal("52998224725", resultado.Valor.Cpf);
        Assert.Equal(usuario.Id, repository.UltimoIdConsultado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ObterUsuarioPorId_QuandoUsuarioIdEhNuloOuVazio_DeveRetornarFalhaSemConsultarRepositorio(string? usuarioIdInvalido)
    {
        // Arrange
        var repository = new FakeUsuarioRepository();
        var service = new UsuarioApplicationService(repository, NullLogger<UsuarioApplicationService>.Instance);
        var usuarioId = usuarioIdInvalido!;

        // Act
        var resultado = await service.ObterUsuarioPorId(usuarioId, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Id" && e.Mensagem == "Nenhum UsuarioId informado.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Id" && e.Mensagem == "O UsuarioId não é válido.");
        Assert.Equal(0, repository.ObterPorIdCalls);
    }

    [Fact]
    public async Task ObterUsuarioPorId_QuandoUsuarioIdNaoEhGuidValido_DeveRetornarFalhaSemConsultarRepositorio()
    {
        // Arrange
        var repository = new FakeUsuarioRepository();
        var service = new UsuarioApplicationService(repository, NullLogger<UsuarioApplicationService>.Instance);
        var usuarioId = "id-invalido";

        // Act
        var resultado = await service.ObterUsuarioPorId(usuarioId, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.Id" && e.Mensagem == "O UsuarioId não é válido.");
        Assert.Equal(0, repository.ObterPorIdCalls);
    }

    [Fact]
    public async Task ObterUsuarioPorId_QuandoRepositorioLancarExcecao_DeveRetornarFalhaComMensagemDeErro()
    {
        // Arrange
        var repository = new FakeUsuarioRepository
        {
            ExceptionOnGetById = new InvalidOperationException("Usuário não encontrado")
        };
        var service = new UsuarioApplicationService(repository, NullLogger<UsuarioApplicationService>.Instance);
        var usuarioId = Guid.NewGuid().ToString();

        // Act
        var resultado = await service.ObterUsuarioPorId(usuarioId, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao recuperar usuário.");
        Assert.Equal(1, repository.ObterPorIdCalls);
    }

    private sealed class FakeUsuarioRepository : IUsuarioRepository
    {
        public Usuario? UsuarioParaRetornar { get; init; }
        public Exception? ExceptionOnGetById { get; init; }
        public int ObterPorIdCalls { get; private set; }
        public Guid? UltimoIdConsultado { get; private set; }

        public Task<Usuario> ObterPorIdAsync(Guid usuarioId, CancellationToken ct = default)
        {
            ObterPorIdCalls++;
            UltimoIdConsultado = usuarioId;

            if (ExceptionOnGetById != null)
                throw ExceptionOnGetById;

            return Task.FromResult(UsuarioParaRetornar!);
        }

        public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task<Usuario> ObterPorIdentityIdAsync(string identityId, CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task AlterarAsync(Usuario usuario, CancellationToken ct = default) =>
            throw new NotSupportedException();
    }
}
