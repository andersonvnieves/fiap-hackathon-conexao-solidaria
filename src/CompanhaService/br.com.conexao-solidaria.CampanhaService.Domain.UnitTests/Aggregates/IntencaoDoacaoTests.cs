using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Domain.UnitTests.Aggregates;

public sealed class IntencaoDoacaoTests
{
    [Fact]
    public void Criar_QuandoDadosSaoValidos_DeveRetornarSucessoComPropriedadesPreenchidas()
    {
        // Arrange
        var idCampanha = Guid.NewGuid();
        var idempotencyKey = Guid.NewGuid();
        var idDoador = Guid.NewGuid();
        var valorDoacao = 150.75m;

        // Act
        var resultado = IntencaoDoacao.Criar(
            idCampanha,
            idempotencyKey,
            idDoador,
            valorDoacao);

        // Assert
        Assert.True(resultado.EhSucesso);
        Assert.Empty(resultado.Erros);
        Assert.NotNull(resultado.Valor);
        Assert.NotEqual(Guid.Empty, resultado.Valor.Id);
        Assert.Equal(idCampanha, resultado.Valor.IdCampanha);
        Assert.Equal(idempotencyKey, resultado.Valor.IdempotencyKey);
        Assert.Equal(idDoador, resultado.Valor.IdDoador);
        Assert.Equal(valorDoacao, resultado.Valor.ValorDoacao);
        Assert.Equal(StatusIntencaoDoacao.Pendente, resultado.Valor.Status);
    }

    [Fact]
    public void Criar_QuandoIdCampanhaEhVazio_DeveRetornarFalha()
    {
        // Arrange
        var idCampanha = Guid.Empty;
        var idempotencyKey = Guid.NewGuid();
        var idDoador = Guid.NewGuid();

        // Act
        var resultado = IntencaoDoacao.Criar(
            idCampanha,
            idempotencyKey,
            idDoador,
            100m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdCampanha" && e.Mensagem == "IdCampanha nao pode ser nulo.");
    }

    [Fact]
    public void Criar_QuandoIdempotencyKeyEhVazio_DeveRetornarFalha()
    {
        // Arrange
        var idCampanha = Guid.NewGuid();
        var idempotencyKey = Guid.Empty;
        var idDoador = Guid.NewGuid();

        // Act
        var resultado = IntencaoDoacao.Criar(
            idCampanha,
            idempotencyKey,
            idDoador,
            100m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdempotencyKey" && e.Mensagem == "IdempotencyKey nao pode ser nulo.");
    }

    [Fact]
    public void Criar_QuandoIdDoadorEhVazio_DeveRetornarFalha()
    {
        // Arrange
        var idCampanha = Guid.NewGuid();
        var idempotencyKey = Guid.NewGuid();
        var idDoador = Guid.Empty;

        // Act
        var resultado = IntencaoDoacao.Criar(
            idCampanha,
            idempotencyKey,
            idDoador,
            100m);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdDoador" && e.Mensagem == "IdDoador nao pode ser nulo.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50.25)]
    public void Criar_QuandoValorDoacaoEhMenorOuIgualAZero_DeveRetornarFalha(double valorInvalido)
    {
        // Arrange
        var idCampanha = Guid.NewGuid();
        var idempotencyKey = Guid.NewGuid();
        var idDoador = Guid.NewGuid();
        var valorDoacao = (decimal)valorInvalido;

        // Act
        var resultado = IntencaoDoacao.Criar(
            idCampanha,
            idempotencyKey,
            idDoador,
            valorDoacao);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Single(resultado.Erros);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.ValorDoacao" && e.Mensagem == "Valor Doacao deve ser um valor maior que 0.");
    }

    [Fact]
    public void Criar_QuandoTodosOsDadosSaoInvalidos_DeveRetornarFalhaComTodosOsErros()
    {
        // Arrange
        var idCampanha = Guid.Empty;
        var idempotencyKey = Guid.Empty;
        var idDoador = Guid.Empty;
        var valorDoacao = 0m;

        // Act
        var resultado = IntencaoDoacao.Criar(
            idCampanha,
            idempotencyKey,
            idDoador,
            valorDoacao);

        // Assert
        Assert.False(resultado.EhSucesso);
        Assert.Null(resultado.Valor);
        Assert.Equal(4, resultado.Erros.Count);
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdCampanha" && e.Mensagem == "IdCampanha nao pode ser nulo.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdempotencyKey" && e.Mensagem == "IdempotencyKey nao pode ser nulo.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.IdDoador" && e.Mensagem == "IdDoador nao pode ser nulo.");
        Assert.Contains(resultado.Erros, e => e.Codigo == "Campanha.ValorDoacao" && e.Mensagem == "Valor Doacao deve ser um valor maior que 0.");
    }
}
