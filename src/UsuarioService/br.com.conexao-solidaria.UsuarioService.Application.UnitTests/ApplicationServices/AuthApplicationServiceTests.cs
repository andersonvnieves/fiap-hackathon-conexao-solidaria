using br.com.conexao_solidaria.UsuarioService.Application.Abstractions;
using br.com.conexao_solidaria.UsuarioService.Application.ApplicationService;
using br.com.conexao_solidaria.UsuarioService.Application.DTOs;
using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using br.com.conexao_solidaria.UsuarioService.Domain.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;

namespace br.com.conexao_solidaria.UsuarioService.Application.UnitTests.ApplicationServices;

public sealed class AuthApplicationServiceTests
{
    [Fact]
    public async Task SignUpAsync_QuandoDadosSaoValidos_DeveIniciarTransacaoExecutarCommitERetornarUsuario()
    {
        // Arrange
        var identityIdEsperado = Guid.NewGuid().ToString();
        var unitOfWork = new FakeUnitOfWork();
        var identityService = new FakeIdentityService { IdentityIdToReturn = identityIdEsperado };
        var usuarioRepository = new FakeUsuarioRepository();
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.SignUpAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal("Ana Oliveira", resultado.Valor.Nome);
        Assert.Equal(request.Email, resultado.Valor.Email);
        Assert.Equal(request.Cpf, resultado.Valor.Cpf);
        Assert.NotEqual(Guid.Empty, resultado.Valor.Id);
        Assert.Equal(1, unitOfWork.BeginCalls);
        Assert.Equal(1, unitOfWork.CommitCalls);
        Assert.Equal(0, unitOfWork.RollbackCalls);
        Assert.Single(usuarioRepository.UsuariosAdicionados);
        Assert.Equal(identityIdEsperado, usuarioRepository.UsuariosAdicionados[0].IdentityId);
    }

    [Fact]
    public async Task SignUpAsync_QuandoIdentityServiceFalhar_DeveExecutarRollbackENaoExecutarCommit()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork();
        var identityService = new FakeIdentityService { ExceptionOnCreate = new ApplicationException("Erro no Identity") };
        var usuarioRepository = new FakeUsuarioRepository();
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.SignUpAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao criar usuário.");
        Assert.Equal(1, unitOfWork.BeginCalls);
        Assert.Equal(0, unitOfWork.CommitCalls);
        Assert.Equal(1, unitOfWork.RollbackCalls);
        Assert.Empty(usuarioRepository.UsuariosAdicionados);
    }

    [Fact]
    public async Task SignUpAsync_QuandoIdentityIdRetornadoEhInvalido_DeveExecutarRollbackENaoPersistirUsuario()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork();
        var identityService = new FakeIdentityService { IdentityIdToReturn = "identity-invalido" };
        var usuarioRepository = new FakeUsuarioRepository();
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.SignUpAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Usuario.IdentityId");
        Assert.Equal(1, unitOfWork.BeginCalls);
        Assert.Equal(0, unitOfWork.CommitCalls);
        Assert.Equal(1, unitOfWork.RollbackCalls);
        Assert.Empty(usuarioRepository.UsuariosAdicionados);
    }

    [Fact]
    public async Task SignUpAsync_QuandoRepositorioFalhar_DeveExecutarRollbackENaoExecutarCommit()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork();
        var identityService = new FakeIdentityService { IdentityIdToReturn = Guid.NewGuid().ToString() };
        var usuarioRepository = new FakeUsuarioRepository { ExceptionOnAdd = new InvalidOperationException("Erro ao persistir") };
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.SignUpAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao criar usuário.");
        Assert.Equal(1, unitOfWork.BeginCalls);
        Assert.Equal(0, unitOfWork.CommitCalls);
        Assert.Equal(1, unitOfWork.RollbackCalls);
    }

    [Fact]
    public async Task SignUpAsync_QuandoCommitFalhar_DeveExecutarRollbackERetornarErro()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork { ExceptionOnCommit = new InvalidOperationException("Erro no commit") };
        var identityService = new FakeIdentityService { IdentityIdToReturn = Guid.NewGuid().ToString() };
        var usuarioRepository = new FakeUsuarioRepository();
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.SignUpAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao criar usuário.");
        Assert.Equal(1, unitOfWork.BeginCalls);
        Assert.Equal(1, unitOfWork.CommitCalls);
        Assert.Equal(1, unitOfWork.RollbackCalls);
    }

    [Fact]
    public async Task SignUpAsync_QuandoRollbackTambemFalhar_DeveRetornarErroDeCriacaoSemPropagarExcecao()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork { ExceptionOnRollback = new InvalidOperationException("Erro no rollback") };
        var identityService = new FakeIdentityService { ExceptionOnCreate = new ApplicationException("Erro no Identity") };
        var usuarioRepository = new FakeUsuarioRepository();
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.SignUpAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao criar usuário.");
        Assert.Equal(1, unitOfWork.RollbackCalls);
    }

    [Fact]
    public async Task SignUpAsync_QuandoDadosForemInvalidos_NaoDeveIniciarTransacao()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork();
        var identityService = new FakeIdentityService();
        var usuarioRepository = new FakeUsuarioRepository();
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), unitOfWork);
        var requestInvalida = new SignUpRequest
        {
            PrimeiroNome = "",
            Sobrenome = "Oliveira",
            Email = "email-invalido",
            Cpf = "123",
            Senha = "Password123!"
        };

        // Act
        var resultado = await service.SignUpAsync(requestInvalida, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Equal(0, unitOfWork.BeginCalls);
        Assert.Equal(0, unitOfWork.CommitCalls);
        Assert.Equal(0, unitOfWork.RollbackCalls);
        Assert.Equal(0, identityService.CriarUsuarioCalls);
    }

    [Fact]
    public async Task SignInAsync_QuandoCredenciaisSaoValidas_DeveRetornarSucessoComToken()
    {
        // Arrange
        var identityId = Guid.NewGuid().ToString();
        var usuario = CriarUsuarioValido(identityId);
        var identityService = new FakeIdentityService { IdentityIdToReturn = identityId };
        var usuarioRepository = new FakeUsuarioRepository { UsuarioParaRetornar = usuario };
        var tokenService = new FakeTokenService { TokenToReturn = "jwt-token-gerado" };
        var service = CriarService(usuarioRepository, identityService, tokenService, new FakeUnitOfWork());
        var request = CriarSignInValido();

        // Act
        var resultado = await service.SignInAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal("jwt-token-gerado", resultado.Valor.Token);
        Assert.Equal(1, identityService.AutenticarUsuarioCalls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task SignInAsync_QuandoSenhaEhNulaOuVazia_DeveRetornarFalhaSemAutenticar(string? senhaInvalida)
    {
        // Arrange
        var identityService = new FakeIdentityService();
        var service = CriarService(new FakeUsuarioRepository(), identityService, new FakeTokenService(), new FakeUnitOfWork());
        var request = new SignInRequest
        {
            Email = "ana.oliveira@exemplo.com",
            Senha = senhaInvalida!
        };

        // Act
        var resultado = await service.SignInAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Senha não pode ser vazia.");
        Assert.Equal(0, identityService.AutenticarUsuarioCalls);
    }

    [Fact]
    public async Task SignInAsync_QuandoEmailEhInvalido_DeveRetornarFalhaSemAutenticar()
    {
        // Arrange
        var identityService = new FakeIdentityService();
        var service = CriarService(new FakeUsuarioRepository(), identityService, new FakeTokenService(), new FakeUnitOfWork());
        var request = new SignInRequest
        {
            Email = "email-invalido",
            Senha = "Password123!"
        };

        // Act
        var resultado = await service.SignInAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Email com formato inválido.");
        Assert.Equal(0, identityService.AutenticarUsuarioCalls);
    }

    [Fact]
    public async Task SignInAsync_QuandoIdentityServiceFalhar_DeveRetornarFalhaDeAutenticacao()
    {
        // Arrange
        var identityService = new FakeIdentityService { ExceptionOnAuth = new ApplicationException("Email ou Senha incorretos.") };
        var service = CriarService(new FakeUsuarioRepository(), identityService, new FakeTokenService(), new FakeUnitOfWork());
        var request = CriarSignInValido();

        // Act
        var resultado = await service.SignInAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao autenticar usuário.");
    }

    [Fact]
    public async Task SignInAsync_QuandoRepositorioFalhar_DeveRetornarFalhaDeAutenticacao()
    {
        // Arrange
        var identityService = new FakeIdentityService { IdentityIdToReturn = Guid.NewGuid().ToString() };
        var usuarioRepository = new FakeUsuarioRepository { ExceptionOnGetByIdentityId = new InvalidOperationException("Não encontrado") };
        var service = CriarService(usuarioRepository, identityService, new FakeTokenService(), new FakeUnitOfWork());
        var request = CriarSignInValido();

        // Act
        var resultado = await service.SignInAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao autenticar usuário.");
    }

    [Fact]
    public async Task SignInAsync_QuandoTokenServiceFalhar_DeveRetornarFalhaDeAutenticacao()
    {
        // Arrange
        var identityId = Guid.NewGuid().ToString();
        var identityService = new FakeIdentityService { IdentityIdToReturn = identityId };
        var usuarioRepository = new FakeUsuarioRepository { UsuarioParaRetornar = CriarUsuarioValido(identityId) };
        var tokenService = new FakeTokenService { ExceptionOnGenerate = new InvalidOperationException("Erro ao gerar token") };
        var service = CriarService(usuarioRepository, identityService, tokenService, new FakeUnitOfWork());
        var request = CriarSignInValido();

        // Act
        var resultado = await service.SignInAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao autenticar usuário.");
    }

    private static AuthApplicationService CriarService(
        IUsuarioRepository usuarioRepository,
        IIdentityService identityService,
        ITokenService tokenService,
        IUnitOfWork unitOfWork) =>
        new(
            usuarioRepository,
            NullLogger<AuthApplicationService>.Instance,
            identityService,
            tokenService,
            unitOfWork);

    private static SignUpRequest CriarRequestValida() => new()
    {
        PrimeiroNome = "Ana",
        Sobrenome = "Oliveira",
        Email = "ana.oliveira@exemplo.com",
        Cpf = "52998224725",
        Senha = "Password123!"
    };

    private static SignInRequest CriarSignInValido() => new()
    {
        Email = "ana.oliveira@exemplo.com",
        Senha = "Password123!"
    };

    private static Usuario CriarUsuarioValido(string identityId) =>
        Usuario.Criar(
            Nome.Criar("Ana", "Oliveira").Valor!,
            Email.Criar("ana.oliveira@exemplo.com").Valor!,
            Cpf.Criar("52998224725").Valor!,
            identityId,
            PerfilContaUsuario.Doador).Valor!;

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int BeginCalls { get; private set; }
        public int CommitCalls { get; private set; }
        public int RollbackCalls { get; private set; }
        public Exception? ExceptionOnCommit { get; init; }
        public Exception? ExceptionOnRollback { get; init; }

        public Task BeginTransactionAsync(CancellationToken ct = default)
        {
            BeginCalls++;
            return Task.CompletedTask;
        }

        public Task CommitAsync(CancellationToken ct = default)
        {
            CommitCalls++;
            if (ExceptionOnCommit != null)
                throw ExceptionOnCommit;

            return Task.CompletedTask;
        }

        public Task RollbackAsync(CancellationToken ct = default)
        {
            RollbackCalls++;
            if (ExceptionOnRollback != null)
                throw ExceptionOnRollback;

            return Task.CompletedTask;
        }
    }

    private sealed class FakeIdentityService : IIdentityService
    {
        public string IdentityIdToReturn { get; init; } = Guid.NewGuid().ToString();
        public Exception? ExceptionOnCreate { get; init; }
        public Exception? ExceptionOnAuth { get; init; }
        public int CriarUsuarioCalls { get; private set; }
        public int AutenticarUsuarioCalls { get; private set; }

        public Task<string> CriarUsuarioAsync(string email, string password, string role)
        {
            CriarUsuarioCalls++;
            if (ExceptionOnCreate != null)
                throw ExceptionOnCreate;

            return Task.FromResult(IdentityIdToReturn);
        }

        public Task<string> AutenticarUsuarioAsync(string email, string password)
        {
            AutenticarUsuarioCalls++;
            if (ExceptionOnAuth != null)
                throw ExceptionOnAuth;

            return Task.FromResult(IdentityIdToReturn);
        }

        public bool UsuarioEstaAutenticadoAsync() => false;
        public IEnumerable<string> ObterRolesDeUsuarioAutenticadoAsync() => [];
        public Task TrocarRoleDeUsuarioAsync(string identityUserId, string role) => Task.CompletedTask;
    }

    private sealed class FakeUsuarioRepository : IUsuarioRepository
    {
        public List<Usuario> UsuariosAdicionados { get; } = [];
        public Usuario? UsuarioParaRetornar { get; init; }
        public Exception? ExceptionOnAdd { get; init; }
        public Exception? ExceptionOnGetByIdentityId { get; init; }

        public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default)
        {
            if (ExceptionOnAdd != null)
                throw ExceptionOnAdd;

            UsuariosAdicionados.Add(usuario);
            return Task.CompletedTask;
        }

        public Task<Usuario> ObterPorIdentityIdAsync(string identityId, CancellationToken ct = default)
        {
            if (ExceptionOnGetByIdentityId != null)
                throw ExceptionOnGetByIdentityId;

            return Task.FromResult(UsuarioParaRetornar!);
        }

        public Task<Usuario> ObterPorIdAsync(Guid usuarioId, CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task AlterarAsync(Usuario usuario, CancellationToken ct = default) =>
            throw new NotSupportedException();
    }

    private sealed class FakeTokenService : ITokenService
    {
        public string TokenToReturn { get; init; } = "fake-token";
        public Exception? ExceptionOnGenerate { get; init; }

        public Task<string> GerarTokenAsync(Usuario usuario)
        {
            if (ExceptionOnGenerate != null)
                throw ExceptionOnGenerate;

            return Task.FromResult(TokenToReturn);
        }
    }
}
