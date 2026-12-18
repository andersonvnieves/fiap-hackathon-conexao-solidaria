using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Domain.UnitTests.Aggregates;

public sealed class CampanhaTests
{
    private static DateOnly ObterDataFutura(int dias = 1) =>
        DateOnly.FromDateTime(DateTime.Now).AddDays(dias);

    private static Campanha CriarCampanhaComStatus(StatusCampanha status) =>
        new(
            Guid.NewGuid(),
            "Campanha de Inverno",
            "Arrecadação de agasalhos e cobertores.",
            ObterDataFutura(1),
            ObterDataFutura(30),
            1000m,
            status);

    [Fact]
    public void Criar_QuandoDadosSaoValidos_DeveRetornarSucessoComPropriedadesPreenchidas()
    {
        // Arrange
        var titulo = "Campanha de Inverno";
        var descricao = "Arrecadação de agasalhos e cobertores.";
        var dataInicio = ObterDataFutura(1);
        var dataFim = ObterDataFutura(30);
        var metaFinanceira = 5000m;

        // Act
        var resultado = Campanha.Criar(
            titulo,
            descricao,
            dataInicio,
            dataFim,
            metaFinanceira);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.Empty(resultado.Erros);
        Assert.NotNull(resultado.Valor);
        Assert.NotEqual(Guid.Empty, resultado.Valor.Id);
        Assert.Equal(titulo, resultado.Valor.Titulo);
        Assert.Equal(descricao, resultado.Valor.Descricao);
        Assert.Equal(dataInicio, resultado.Valor.DataInicio);
        Assert.Equal(dataFim, resultado.Valor.DataFim);
        Assert.Equal(metaFinanceira, resultado.Valor.MetaFinanceira);
        Assert.Equal(StatusCampanha.Ativa, resultado.Valor.Status);
    }

    [Fact]
    public void Criar_QuandoDataFimEhIgualDataInicio_DeveRetornarSucesso()
    {
        // Arrange
        var data = ObterDataFutura(5);

        // Act
        var resultado = Campanha.Criar(
            "Campanha Relâmpago",
            "Ação solidária de um dia.",
            data,
            data,
            250m);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.Empty(resultado.Erros);
        Assert.NotNull(resultado.Valor);
        Assert.Equal(data, resultado.Valor.DataInicio);
        Assert.Equal(data, resultado.Valor.DataFim);
        Assert.Equal(StatusCampanha.Ativa, resultado.Valor.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Criar_QuandoTituloEhNuloOuVazio_DeveRetornarFalha(string? tituloInvalido)
    {
        // Arrange
        var titulo = tituloInvalido!;
        var dataInicio = ObterDataFutura(1);
        var dataFim = ObterDataFutura(10);

        // Act
        var resultado = Campanha.Criar(
            titulo,
            "Descrição válida",
            dataInicio,
            dataFim,
            1000m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Titulo" && e.Mensagem == "Título nao pode ser nulo.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Criar_QuandoDescricaoEhNulaOuVazia_DeveRetornarFalha(string? descricaoInvalida)
    {
        // Arrange
        var descricao = descricaoInvalida!;
        var dataInicio = ObterDataFutura(1);
        var dataFim = ObterDataFutura(10);

        // Act
        var resultado = Campanha.Criar(
            "Título válido",
            descricao,
            dataInicio,
            dataFim,
            1000m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Descricao" && e.Mensagem == "Descricao nao pode ser nulo.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Criar_QuandoDataInicioEhHojeOuPassado_DeveRetornarFalha(int diasOffset)
    {
        // Arrange
        var dataInicio = DateOnly.FromDateTime(DateTime.Now).AddDays(diasOffset);
        var dataFim = ObterDataFutura(10);

        // Act
        var resultado = Campanha.Criar(
            "Título válido",
            "Descrição válida",
            dataInicio,
            dataFim,
            1000m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataInicio" && e.Mensagem == "Data Inicio nao pode ser no passado.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Criar_QuandoDataFimEhHojeOuPassado_DeveRetornarFalha(int diasOffset)
    {
        // Arrange
        var dataInicio = ObterDataFutura(1);
        var dataFim = DateOnly.FromDateTime(DateTime.Now).AddDays(diasOffset);

        // Act
        var resultado = Campanha.Criar(
            "Título válido",
            "Descrição válida",
            dataInicio,
            dataFim,
            1000m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Equal(2, resultado.Erros.Count);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataFim" && e.Mensagem == "Data Fim nao pode ser no passado.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataFim" && e.Mensagem == "Data Fim deve ser igual ou maior que Data Inicio.");
    }

    [Fact]
    public void Criar_QuandoDataFimEhMenorQueDataInicio_DeveRetornarFalha()
    {
        // Arrange
        var dataInicio = ObterDataFutura(10);
        var dataFim = ObterDataFutura(5);

        // Act
        var resultado = Campanha.Criar(
            "Título válido",
            "Descrição válida",
            dataInicio,
            dataFim,
            1000m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataFim" && e.Mensagem == "Data Fim deve ser igual ou maior que Data Inicio.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100.5)]
    public void Criar_QuandoMetaFinanceiraEhMenorOuIgualAZero_DeveRetornarFalha(double metaInvalida)
    {
        // Arrange
        var dataInicio = ObterDataFutura(1);
        var dataFim = ObterDataFutura(10);
        var metaFinanceira = (decimal)metaInvalida;

        // Act
        var resultado = Campanha.Criar(
            "Título válido",
            "Descrição válida",
            dataInicio,
            dataFim,
            metaFinanceira);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.MetaFinanceira" && e.Mensagem == "Meta Financeira deve ser um valor maior que 0.");
    }

    [Fact]
    public void Criar_QuandoTodosOsDadosSaoInvalidos_DeveRetornarFalhaComTodosOsErros()
    {
        // Arrange
        var dataInicio = DateOnly.FromDateTime(DateTime.Now);
        var dataFim = DateOnly.FromDateTime(DateTime.Now).AddDays(-1);

        // Act
        var resultado = Campanha.Criar(
            string.Empty,
            string.Empty,
            dataInicio,
            dataFim,
            0m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Equal(6, resultado.Erros.Count);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Titulo" && e.Mensagem == "Título nao pode ser nulo.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Descricao" && e.Mensagem == "Descricao nao pode ser nulo.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataInicio" && e.Mensagem == "Data Inicio nao pode ser no passado.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataFim" && e.Mensagem == "Data Fim nao pode ser no passado.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.DataFim" && e.Mensagem == "Data Fim deve ser igual ou maior que Data Inicio.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.MetaFinanceira" && e.Mensagem == "Meta Financeira deve ser um valor maior que 0.");
    }

    [Fact]
    public void ValidarRecebimentoDoacao_QuandoCampanhaEstaAtiva_DeveRetornarSucesso()
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(StatusCampanha.Ativa);

        // Act
        var resultado = campanha.ValidarRecebimentoDoacao();

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.Empty(resultado.Erros);
    }

    [Theory]
    [InlineData(StatusCampanha.Concluida)]
    [InlineData(StatusCampanha.Cancelada)]
    public void ValidarRecebimentoDoacao_QuandoCampanhaEstaConcluidaOuCancelada_DeveRetornarFalha(StatusCampanha statusEncerrado)
    {
        // Arrange
        var campanha = CriarCampanhaComStatus(statusEncerrado);

        // Act
        var resultado = campanha.ValidarRecebimentoDoacao();

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Encerrada" && e.Mensagem == "Campanha não aceita doações.");
    }

    [Fact]
    public void ValidarCampanhaId_QuandoGuidEhValido_DeveRetornarSucessoComGuid()
    {
        // Arrange
        var guidEsperado = Guid.NewGuid();

        // Act
        var resultado = Campanha.ValidarCampanhaId(guidEsperado.ToString());

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.Empty(resultado.Erros);
        Assert.Equal(guidEsperado, resultado.Valor);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidarCampanhaId_QuandoCampanhaIdEhNuloOuVazio_DeveRetornarFalha(string? campanhaIdInvalido)
    {
        // Arrange
        var campanhaId = campanhaIdInvalido!;

        // Act
        var resultado = Campanha.ValidarCampanhaId(campanhaId);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Equal(2, resultado.Erros.Count);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "Nenhum UsuarioId informado.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "O CampanhaId não é válido.");
    }

    [Fact]
    public void ValidarCampanhaId_QuandoCampanhaIdNaoEhGuidValido_DeveRetornarFalha()
    {
        // Arrange
        var campanhaId = "id-invalido";

        // Act
        var resultado = Campanha.ValidarCampanhaId(campanhaId);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.Id" && e.Mensagem == "O CampanhaId não é válido.");
    }
}
