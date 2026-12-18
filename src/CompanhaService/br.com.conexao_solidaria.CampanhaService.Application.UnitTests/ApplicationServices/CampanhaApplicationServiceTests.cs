using br.com.conexao_solidaria.CampanhaService.Application.ApplicationServices;
using br.com.conexao_solidaria.CampanhaService.Application.DTOs;
using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace br.com.conexao_solidaria.CampanhaService.Application.UnitTests.ApplicationServices;

public sealed class CampanhaApplicationServiceTests
{
    private static DateOnly ObterDataFutura(int dias = 1) =>
        DateOnly.FromDateTime(DateTime.Now).AddDays(dias);

    private static CampanhaApplicationService CriarService(ICampanhaRepository campanhaRepository) =>
        new(campanhaRepository, NullLogger<CampanhaApplicationService>.Instance);

    private static CriarCampanhaRequest CriarRequestValida() => new()
    {
        Titulo = "Campanha de Inverno",
        Descricao = "Arrecadação de agasalhos e cobertores.",
        DataInicio = ObterDataFutura(1),
        DataFim = ObterDataFutura(30),
        MetaFinanceira = 5000m
    };

    private static Campanha CriarCampanhaValida(StatusCampanha status = StatusCampanha.Ativa) =>
        new(
            Guid.NewGuid(),
            "Campanha de Inverno",
            "Arrecadação de agasalhos e cobertores.",
            ObterDataFutura(1),
            ObterDataFutura(30),
            5000m,
            status);

    [Fact]
    public async Task CriarCampanhaAsync_QuandoDadosSaoValidos_DevePersistirERetornarSucessoComCampanhaResponse()
    {
        // Arrange
        var repository = new FakeCampanhaRepository();
        var service = CriarService(repository);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.CriarCampanhaAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.NotEqual(Guid.Empty, resultado.Valor.Id);
        Assert.Equal(request.Titulo, resultado.Valor.Titulo);
        Assert.Equal(request.Descricao, resultado.Valor.Descricao);
        Assert.Equal(request.DataInicio, resultado.Valor.DataInicio);
        Assert.Equal(request.DataFim, resultado.Valor.DataFim);
        Assert.Equal(request.MetaFinanceira, resultado.Valor.MetaFinanceira);
        Assert.Single(repository.CampanhasAdicionadas);
        Assert.Equal(resultado.Valor.Id, repository.CampanhasAdicionadas[0].Id);
        Assert.Equal(StatusCampanha.Ativa, repository.CampanhasAdicionadas[0].Status);
    }

    [Fact]
    public async Task CriarCampanhaAsync_QuandoDadosSaoInvalidos_DeveRetornarFalhaSemPersistir()
    {
        // Arrange
        var repository = new FakeCampanhaRepository();
        var service = CriarService(repository);
        var requestInvalida = new CriarCampanhaRequest
        {
            Titulo = string.Empty,
            Descricao = string.Empty,
            DataInicio = DateOnly.FromDateTime(DateTime.Now),
            DataFim = DateOnly.FromDateTime(DateTime.Now).AddDays(-1),
            MetaFinanceira = 0m
        };

        // Act
        var resultado = await service.CriarCampanhaAsync(requestInvalida, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Titulo");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Descricao");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataInicio");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataFim");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.MetaFinanceira");
        Assert.Empty(repository.CampanhasAdicionadas);
    }

    [Fact]
    public async Task CriarCampanhaAsync_QuandoRepositorioFalhar_DeveRetornarFalhaComMensagemDeErro()
    {
        // Arrange
        var repository = new FakeCampanhaRepository
        {
            ExceptionOnAdd = new InvalidOperationException("Erro ao persistir campanha")
        };
        var service = CriarService(repository);
        var request = CriarRequestValida();

        // Act
        var resultado = await service.CriarCampanhaAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao criar campanha.");
    }

    [Fact]
    public async Task ObterCampanhaPorIdAsync_QuandoCampanhaExiste_DeveRetornarSucessoEConsultarRepositorio()
    {
        // Arrange
        var campanha = CriarCampanhaValida();
        var repository = new FakeCampanhaRepository { CampanhaParaRetornar = campanha };
        var service = CriarService(repository);

        // Act
        var resultado = await service.ObterCampanhaPorIdAsync(campanha.Id.ToString(), CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(1, repository.ObterPorIdCalls);
        Assert.Equal(campanha.Id, repository.UltimoIdConsultado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ObterCampanhaPorIdAsync_QuandoCampanhaIdEhNuloOuVazio_DeveRetornarFalhaSemConsultarRepositorio(string? campanhaIdInvalido)
    {
        // Arrange
        var repository = new FakeCampanhaRepository();
        var service = CriarService(repository);
        var campanhaId = campanhaIdInvalido!;

        // Act
        var resultado = await service.ObterCampanhaPorIdAsync(campanhaId, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "Nenhum UsuarioId informado.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "O CampanhaId não é válido.");
        Assert.Equal(0, repository.ObterPorIdCalls);
    }

    [Fact]
    public async Task ObterCampanhaPorIdAsync_QuandoCampanhaIdNaoEhGuidValido_DeveRetornarFalhaSemConsultarRepositorio()
    {
        // Arrange
        var repository = new FakeCampanhaRepository();
        var service = CriarService(repository);
        var campanhaId = "id-invalido";

        // Act
        var resultado = await service.ObterCampanhaPorIdAsync(campanhaId, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "O CampanhaId não é válido.");
        Assert.Equal(0, repository.ObterPorIdCalls);
    }

    [Fact]
    public async Task ObterCampanhaPorIdAsync_QuandoRepositorioLancarExcecao_DeveRetornarFalhaComMensagemDeErro()
    {
        // Arrange
        var repository = new FakeCampanhaRepository
        {
            ExceptionOnGetById = new InvalidOperationException("Campanha não encontrada")
        };
        var service = CriarService(repository);
        var campanhaId = Guid.NewGuid().ToString();

        // Act
        var resultado = await service.ObterCampanhaPorIdAsync(campanhaId, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao recuperar campanha.");
        Assert.Equal(1, repository.ObterPorIdCalls);
    }

    [Fact]
    public async Task ListarCampanhasAsync_QuandoExistemCampanhas_DeveRetornarListaMapeadaERepassarFiltros()
    {
        // Arrange
        var campanha1 = CriarCampanhaValida(StatusCampanha.Ativa);
        var campanha2 = CriarCampanhaValida(StatusCampanha.Concluida);
        var repository = new FakeCampanhaRepository
        {
            CampanhasFiltradas = [campanha1, campanha2]
        };
        var service = CriarService(repository);
        var request = new ListarCampanhasRequest
        {
            Status = StatusCampanha.Ativa,
            Busca = "Inverno",
            Pagina = 2,
            TamanhoPagina = 10,
            OrdenarPor = "Titulo",
            Descendente = true
        };

        // Act
        var resultado = await service.ListarCampanhasAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(2, resultado.Valor.Count);
        Assert.Equal(campanha1.Id, resultado.Valor[0].Id);
        Assert.Equal(campanha1.Titulo, resultado.Valor[0].Titulo);
        Assert.Equal(campanha1.Descricao, resultado.Valor[0].Descricao);
        Assert.Equal(campanha1.DataInicio, resultado.Valor[0].DataInicio);
        Assert.Equal(campanha1.DataFim, resultado.Valor[0].DataFim);
        Assert.Equal(campanha1.MetaFinanceira, resultado.Valor[0].MetaFinanceira);
        Assert.Equal(campanha1.Status, resultado.Valor[0].Status);
        Assert.Equal(0m, resultado.Valor[0].ValorTotalAcompanhado);
        Assert.Equal(campanha2.Id, resultado.Valor[1].Id);
        Assert.Equal(campanha2.Status, resultado.Valor[1].Status);
        Assert.Equal(1, repository.FiltrarCalls);
        Assert.Equal(request.Status, repository.UltimoStatusFiltrado);
        Assert.Equal(request.Busca, repository.UltimaBuscaFiltrada);
        Assert.Equal(request.Pagina, repository.UltimaPaginaFiltrada);
        Assert.Equal(request.TamanhoPagina, repository.UltimoTamanhoPaginaFiltrado);
        Assert.Equal(request.OrdenarPor, repository.UltimaOrdenacaoFiltrada);
        Assert.Equal(request.Descendente, repository.UltimoDescendenteFiltrado);
    }

    [Fact]
    public async Task ListarCampanhasAsync_QuandoNaoExistemCampanhas_DeveRetornarSucessoComListaVazia()
    {
        // Arrange
        var repository = new FakeCampanhaRepository
        {
            CampanhasFiltradas = []
        };
        var service = CriarService(repository);
        var request = new ListarCampanhasRequest();

        // Act
        var resultado = await service.ListarCampanhasAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Empty(resultado.Valor);
        Assert.Equal(1, repository.FiltrarCalls);
    }

    [Fact]
    public async Task ListarCampanhasAsync_QuandoRepositorioFalhar_DeveRetornarFalhaComMensagemDeErro()
    {
        // Arrange
        var repository = new FakeCampanhaRepository
        {
            ExceptionOnFiltrar = new InvalidOperationException("Erro ao consultar banco")
        };
        var service = CriarService(repository);
        var request = new ListarCampanhasRequest();

        // Act
        var resultado = await service.ListarCampanhasAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao listar campanhas.");
    }

    [Fact]
    public async Task ListarCampanhasAtivasAsync_QuandoExistemCampanhasAtivas_DeveFiltrarPorStatusAtivaERetornarListaMapeada()
    {
        // Arrange
        var campanha = CriarCampanhaValida(StatusCampanha.Ativa);
        var repository = new FakeCampanhaRepository
        {
            CampanhasFiltradas = [campanha]
        };
        var service = CriarService(repository);
        var request = new PaginacaoRequest
        {
            Pagina = 1,
            TamanhoPagina = 15,
            OrdenarPor = "DataInicio",
            Descendente = false
        };

        // Act
        var resultado = await service.ListarCampanhasAtivasAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Single(resultado.Valor);
        Assert.Equal(campanha.Id, resultado.Valor[0].Id);
        Assert.Equal(campanha.Titulo, resultado.Valor[0].Titulo);
        Assert.Equal(campanha.Descricao, resultado.Valor[0].Descricao);
        Assert.Equal(campanha.DataInicio, resultado.Valor[0].DataInicio);
        Assert.Equal(campanha.DataFim, resultado.Valor[0].DataFim);
        Assert.Equal(campanha.MetaFinanceira, resultado.Valor[0].MetaFinanceira);
        Assert.Equal(StatusCampanha.Ativa, resultado.Valor[0].Status);
        Assert.Equal(0m, resultado.Valor[0].ValorTotalAcompanhado);
        Assert.Equal(1, repository.FiltrarCalls);
        Assert.Equal(StatusCampanha.Ativa, repository.UltimoStatusFiltrado);
        Assert.Equal(string.Empty, repository.UltimaBuscaFiltrada);
        Assert.Equal(request.Pagina, repository.UltimaPaginaFiltrada);
        Assert.Equal(request.TamanhoPagina, repository.UltimoTamanhoPaginaFiltrado);
        Assert.Equal(request.OrdenarPor, repository.UltimaOrdenacaoFiltrada);
        Assert.Equal(request.Descendente, repository.UltimoDescendenteFiltrado);
    }

    [Fact]
    public async Task ListarCampanhasAtivasAsync_QuandoNaoExistemCampanhasAtivas_DeveRetornarSucessoComListaVazia()
    {
        // Arrange
        var repository = new FakeCampanhaRepository
        {
            CampanhasFiltradas = []
        };
        var service = CriarService(repository);
        var request = new PaginacaoRequest();

        // Act
        var resultado = await service.ListarCampanhasAtivasAsync(request, CancellationToken.None);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.NotNull(resultado.Valor);
        Assert.Empty(resultado.Valor);
        Assert.Equal(StatusCampanha.Ativa, repository.UltimoStatusFiltrado);
    }

    [Fact]
    public async Task ListarCampanhasAtivasAsync_QuandoRepositorioFalhar_DeveRetornarFalhaComMensagemDeErro()
    {
        // Arrange
        var repository = new FakeCampanhaRepository
        {
            ExceptionOnFiltrar = new InvalidOperationException("Erro ao consultar banco")
        };
        var service = CriarService(repository);
        var request = new PaginacaoRequest();

        // Act
        var resultado = await service.ListarCampanhasAtivasAsync(request, CancellationToken.None);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Mensagem == "Erro ao listar campanhas.");
    }

    private sealed class FakeCampanhaRepository : ICampanhaRepository
    {
        public List<Campanha> CampanhasAdicionadas { get; } = [];
        public IList<Campanha> CampanhasFiltradas { get; init; } = [];
        public Campanha? CampanhaParaRetornar { get; init; }
        public Exception? ExceptionOnAdd { get; init; }
        public Exception? ExceptionOnGetById { get; init; }
        public Exception? ExceptionOnFiltrar { get; init; }
        public int ObterPorIdCalls { get; private set; }
        public int FiltrarCalls { get; private set; }
        public Guid? UltimoIdConsultado { get; private set; }
        public StatusCampanha? UltimoStatusFiltrado { get; private set; }
        public string? UltimaBuscaFiltrada { get; private set; }
        public int UltimaPaginaFiltrada { get; private set; }
        public int UltimoTamanhoPaginaFiltrado { get; private set; }
        public string? UltimaOrdenacaoFiltrada { get; private set; }
        public bool UltimoDescendenteFiltrado { get; private set; }

        public Task AdicionarAsync(Campanha campanha, CancellationToken ct = default)
        {
            if (ExceptionOnAdd != null)
                throw ExceptionOnAdd;

            CampanhasAdicionadas.Add(campanha);
            return Task.CompletedTask;
        }

        public Task<(IList<Campanha> Itens, int TotalItens)> FiltrarAsync(
            StatusCampanha? status = null,
            string? busca = null,
            int pagina = 1,
            int tamanhoPagina = 20,
            string? ordenarPor = null,
            bool descendente = false,
            CancellationToken ct = default)
        {
            FiltrarCalls++;
            UltimoStatusFiltrado = status;
            UltimaBuscaFiltrada = busca;
            UltimaPaginaFiltrada = pagina;
            UltimoTamanhoPaginaFiltrado = tamanhoPagina;
            UltimaOrdenacaoFiltrada = ordenarPor;
            UltimoDescendenteFiltrado = descendente;

            if (ExceptionOnFiltrar != null)
                throw ExceptionOnFiltrar;

            return Task.FromResult((CampanhasFiltradas, CampanhasFiltradas.Count));
        }

        public Task<Campanha> ObterPorIdAsync(Guid campanhaId, CancellationToken ct = default)
        {
            ObterPorIdCalls++;
            UltimoIdConsultado = campanhaId;

            if (ExceptionOnGetById != null)
                throw ExceptionOnGetById;

            return Task.FromResult(CampanhaParaRetornar!);
        }

        public Task AlterarAsync(Campanha campanha, CancellationToken ct = default) =>
            throw new NotSupportedException();
    }
}
