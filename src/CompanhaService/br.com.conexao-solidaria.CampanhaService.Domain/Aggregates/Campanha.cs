using br.com.conexao_solidaria.CampanhaService.Domain.Common;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;

public sealed class Campanha
{
    #region Construtores
    public Campanha() { }

    public Campanha(
        Guid id,
        string titulo, 
        string descricao,
        DateOnly dataInicio, 
        DateOnly dataFim, 
        decimal metaFinanceira,
        StatusCampanha status)
    {
        Id = id;
        Titulo = titulo;
        Descricao = descricao;
        DataInicio = dataInicio;
        DataFim = dataFim;
        MetaFinanceira = metaFinanceira;
        Status = status;
    }
    #endregion

    public Guid Id { get; init; }
    public string Titulo { get; init; }
    public string Descricao { get; init; }
    public DateOnly DataInicio { get; init; }
    public DateOnly DataFim { get; init; }
    public decimal MetaFinanceira { get; init; }
    public StatusCampanha Status { get; init; }

    public static Resultado<Campanha> Criar(
        string titulo, 
        string descricao,
        DateOnly dataInicio, 
        DateOnly dataFim, 
        decimal metaFinanceira)
    {
        var erros = new List<Erro>();
        
        if (string.IsNullOrEmpty(titulo))
            erros.Add(new Erro("Campanha.Titulo", "Título nao pode ser nulo."));
        
        if (string.IsNullOrEmpty(descricao))
            erros.Add(new Erro("Campanha.Descricao", "Descricao nao pode ser nulo."));

        if (dataInicio <= DateOnly.FromDateTime(DateTime.Now))
            erros.Add(new Erro("Campanha.DataInicio", "Data Inicio nao pode ser no passado."));

        if (dataFim <= DateOnly.FromDateTime(DateTime.Now))
            erros.Add(new Erro("Campanha.DataFim", "Data Fim nao pode ser no passado."));
        
        if (dataFim < dataInicio)
            erros.Add(new Erro("Campanha.DataFim", "Data Fim deve ser igual ou maior que Data Inicio."));
        
        if (metaFinanceira <= 0)
            erros.Add(new Erro("Campanha.MetaFinanceira", "Meta Financeira deve ser um valor maior que 0."));
        
        if (erros.Any())
            return Resultado<Campanha>.Falha(erros);

        return Resultado<Campanha>.Sucesso(new Campanha(
            Guid.NewGuid(),
            titulo, 
            descricao,
            dataInicio, 
            dataFim, 
            metaFinanceira,
            StatusCampanha.Ativa));
    }
    
    public Resultado ValidarRecebimentoDoacao()
    {
        // Talvez validar data tambem, necessita um Worker para encerrar a campanha
        if (Status is StatusCampanha.Concluida or StatusCampanha.Cancelada)
            return Resultado.Falha(new Erro("Campanha.Encerrada", "Campanha não aceita doações."));

        return Resultado.Sucesso();
    }

    public static Resultado<Guid> ValidarCampanhaId(string campanhaId)
    {
        var erros = new List<Erro>();
        var usuarioGuid = Guid.Empty;

        if (string.IsNullOrWhiteSpace(campanhaId))
        {
            erros.Add(new Erro("Campanha.Id", "Nenhum UsuarioId informado."));
        }

        if (!Guid.TryParse(campanhaId, out usuarioGuid))
        {
            erros.Add(new Erro("Campanha.Id", "O CampanhaId não é válido."));
        }

        if (erros.Any())
            return Resultado<Guid>.Falha(erros);

        return Resultado<Guid>.Sucesso(usuarioGuid);
    }

}