using br.com.conexao_solidaria.CampanhaService.Application.Abstractions;
using br.com.conexao_solidaria.CampanhaService.Application.ApplicationServices;
using br.com.conexao_solidaria.CampanhaService.Application.DTOs;
using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace br.com.conexao_solidaria.CampanhaService.Application.UnitTests.ApplicationServices;

public sealed class IntencaoDoacaoApplicationServiceTests
{
    private static IntencaoDoacaoApplicationService CriarService(
        IIntencaoDoacaoRepository intencaoDoacaoRepository,
        ICampanhaRepository campanhaRepository,
        ICurrentUser currentUser) =>
        new(
            intencaoDoacaoRepository,
            campanhaRepository,
            currentUser,
            NullLogger<CampanhaApplicationService>.Instance);

    private static Campanha CriarCampanhaComStatus(StatusCampanha status = StatusCampanha.Ativa) =>
        new(
            Guid.NewGuid(),
            "Campanha de Inverno",
            "Arrecadação de agasalhos e cobertores.",
            DateOnly.FromDateTime(DateTime.Now).AddDays(1),
            DateOnly.FromDateTime(DateTime.Now).AddDays(30),
            5000m,
            status);

    private static CriarIntencaoDoacaoRequest CriarRequestValida(Guid idCampanha) => new()
    {
        IdCampanha = idCampanha.ToString(),
        IdempotencyKey = Guid.NewGuid().ToString(),
        ValorDoacao = 250m
    };

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoDadosSaoValidos_DevePersistirERetornarSucessoComResponse()
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(StatusCampanha.Ativa);
        var doadorId = Guid.NewGuid();
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var currentUser = new FakeCurrentUser { UserId = doadorId };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = CriarRequestValida(campanha.Id);

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.NotEqual(Guid.Empty, resultado.Valor.Id);
        Assert.Equal(campanha.Id, resultado.Valor.IdCampanha);
        Assert.Equal(doadorId, resultado.Valor.IdDoador);
        Assert.Equal(request.ValorDoacao, resultado.Valor.ValorDoacao);
        Assert.Equal(1, campanhaRepository.ObterPorIdCalls);
        Assert.Equal(campanha.Id, campanhaRepository.UltimoIdConsultado);
        Assert.Single(intencaoRepository.IntencoesAdicionadas);
        Assert.Equal(resultado.Valor.Id, intencaoRepository.IntencoesAdicionadas[0].Id);
        Assert.Equal(Guid.Parse(request.IdempotencyKey), intencaoRepository.IntencoesAdicionadas[0].IdempotencyKey);
        Assert.Equal(StatusIntencaoDoacao.Pendente, intencaoRepository.IntencoesAdicionadas[0].Status);
    }

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoCampanhaNaoEncontrada_DeveRetornarFalhaSemPersistir()
    {
        // Arrange
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = null };
        var currentUser = new FakeCurrentUser { UserId = Guid.NewGuid() };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = CriarRequestValida(Guid.NewGuid());

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Campanha não encontrada.");
        Assert.Empty(intencaoRepository.IntencoesAdicionadas);
    }

    [Theory]
    [InlineData(StatusCampanha.Concluida)]
    [InlineData(StatusCampanha.Cancelada)]
    public async Task CriarIntencaoDoacaoAsync_QuandoCampanhaEstaConcluidaOuCancelada_DeveRetornarFalhaSemPersistir(StatusCampanha statusEncerrado)
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(statusEncerrado);
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var currentUser = new FakeCurrentUser { UserId = Guid.NewGuid() };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = CriarRequestValida(campanha.Id);

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Encerrada" && e.Mensagem == "Campanha não aceita doações.");
        Assert.Empty(intencaoRepository.IntencoesAdicionadas);
    }

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoCampanhaIdEhInvalido_DeveRetornarFalhaSemPersistir()
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(StatusCampanha.Ativa);
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var currentUser = new FakeCurrentUser { UserId = Guid.NewGuid() };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = new CriarIntencaoDoacaoRequest
        {
            IdCampanha = "id-invalido",
            IdempotencyKey = Guid.NewGuid().ToString(),
            ValorDoacao = 100m
        };

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "O CampanhaId não é válido.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdCampanha" && e.Mensagem == "IdCampanha nao pode ser nulo.");
        Assert.Empty(intencaoRepository.IntencoesAdicionadas);
    }

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoIdempotencyKeyEhInvalida_DeveRetornarFalhaSemPersistir()
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(StatusCampanha.Ativa);
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var currentUser = new FakeCurrentUser { UserId = Guid.NewGuid() };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = new CriarIntencaoDoacaoRequest
        {
            IdCampanha = campanha.Id.ToString(),
            IdempotencyKey = "chave-invalida",
            ValorDoacao = 100m
        };

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao registrar intenção de doação.");
        Assert.Empty(intencaoRepository.IntencoesAdicionadas);
    }

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoDadosDeIntencaoSaoInvalidos_DeveRetornarFalhaSemPersistir()
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(StatusCampanha.Ativa);
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var currentUser = new FakeCurrentUser { UserId = Guid.Empty };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = new CriarIntencaoDoacaoRequest
        {
            IdCampanha = campanha.Id.ToString(),
            IdempotencyKey = Guid.Empty.ToString(),
            ValorDoacao = 0m
        };

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdempotencyKey");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdDoador");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.ValorDoacao");
        Assert.Empty(intencaoRepository.IntencoesAdicionadas);
    }

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoRepositorioCampanhaFalhar_DeveRetornarFalhaSemPersistir()
    {
        // Arrange
        var intencaoRepository = new FakeIntencaoDoacaoRepository();
        var campanhaRepository = new FakeCampanhaRepository
        {
            ExceptionOnGetById = new InvalidOperationException("Erro ao buscar campanha")
        };
        var currentUser = new FakeCurrentUser { UserId = Guid.NewGuid() };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = CriarRequestValida(Guid.NewGuid());

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao registrar intenção de doação.");
        Assert.Empty(intencaoRepository.IntencoesAdicionadas);
    }

    [Fact]
    public async Task CriarIntencaoDoacaoAsync_QuandoRepositorioIntencaoFalhar_DeveRetornarFalhaComMensagemDeErro()
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(StatusCampanha.Ativa);
        var intencaoRepository = new FakeIntencaoDoacaoRepository
        {
            ExceptionOnAdd = new InvalidOperationException("Erro ao persistir intenção")
        };
        var campanhaRepository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var currentUser = new FakeCurrentUser { UserId = Guid.NewGuid() };
        var service = CriarService(intencaoRepository, campanhaRepository, currentUser);
        var request = CriarRequestValida(campanha.Id);

        // Act
        var resultado = await service.CriarIntencaoDoacaoAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao registrar intenção de doação.");
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public Guid UserId { get; init; } = Guid.NewGuid();
        public string Name { get; init; } = "Ana Oliveira";
        public string Email { get; init; } = "ana.oliveira@exemplo.com";
    }

    private sealed class FakeIntencaoDoacaoRepository : IIntencaoDoacaoRepository
    {
        public List<IntencaoDoacao> IntencoesAdicionadas { get; } = [];
        public Exception? ExceptionOnAdd { get; init; }

        public Task AdicionarAsync(IntencaoDoacao intencaoDoacao, CancellationToken ct = default)
        {
            if (ExceptionOnAdd != null)
                throw ExceptionOnAdd;

            IntencoesAdicionadas.Add(intencaoDoacao);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeCampanhaRepository : ICampanhaRepository
    {
        public Campanha? CampanhaParaRetornar { get; init; }
        public Exception? ExceptionOnGetById { get; init; }
        public int ObterPorIdCalls { get; private set; }
        public Guid? UltimoIdConsultado { get; private set; }

        public Task<Campanha> ObterPorIdAsync(Guid campanhaId, CancellationToken ct = default)
        {
            ObterPorIdCalls++;
            UltimoIdConsultado = campanhaId;

            if (ExceptionOnGetById != null)
                throw ExceptionOnGetById;

            return Task.FromResult(CampanhaParaRetornar!);
        }

        public Task AdicionarAsync(Campanha campanha, CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task<(IList<Campanha> Itens, int TotalItens)> FiltrarAsync(
            StatusCampanha? status = null,
            string? busca = null,
            int pagina = 1,
            int tamanhoPagina = 20,
            string? ordenarPor = null,
            bool descendente = false,
            CancellationToken ct = default) =>
            throw new NotSupportedException();

        public Task AlterarAsync(Campanha campanha, CancellationToken ct = default) =>
            throw new NotSupportedException();
    }
}
