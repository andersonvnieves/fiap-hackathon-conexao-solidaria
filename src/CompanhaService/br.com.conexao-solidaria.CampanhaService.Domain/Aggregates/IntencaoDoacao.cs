using System.Runtime.InteropServices.JavaScript;
using br.com.conexao_solidaria.CampanhaService.Domain.Common;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;

public sealed class IntencaoDoacao
{
    #region Construtores

    public IntencaoDoacao() { }

    public IntencaoDoacao(
        Guid id,
        Guid idempotencyKey,
        Guid idCampanha,
        Guid idDoador,
        decimal valorDoacao,
        StatusIntencaoDoacao status)
    {
        Id = id;
        IdempotencyKey = idempotencyKey;
        IdCampanha = idCampanha;
        IdDoador = idDoador;
        ValorDoacao = valorDoacao;
        Status = status;
    }
    #endregion

    public Guid Id { get; init; }
    public Guid IdempotencyKey { get; init; }
    public Guid IdCampanha { get; init; }
    public Guid IdDoador { get; init; }
    public decimal ValorDoacao { get; init; }
    public StatusIntencaoDoacao Status { get; init; }
    public DateTime Timestamp { get; init; }

    public static Resultado<IntencaoDoacao> Criar(
        Guid idCampanha,
        Guid idempotencyKey,
        Guid idDoador,
        decimal valorDoacao)
    {
        var erros = new List<Erro>();
        
        if (idCampanha == Guid.Empty)
            erros.Add(new Erro("Campanha.IdCampanha", "IdCampanha nao pode ser nulo."));
        
        if (idempotencyKey == Guid.Empty)
            erros.Add(new Erro("Campanha.IdempotencyKey", "IdempotencyKey nao pode ser nulo."));
        
        if (idDoador == Guid.Empty)
            erros.Add(new Erro("Campanha.IdDoador", "IdDoador nao pode ser nulo."));
        
        if (valorDoacao <= 0)
            erros.Add(new Erro("Campanha.ValorDoacao", "Valor Doacao deve ser um valor maior que 0."));
        
        if (erros.Any())
            return Resultado<IntencaoDoacao>.Falha(erros);
        
        return Resultado<IntencaoDoacao>.Sucesso(new IntencaoDoacao(
            Guid.NewGuid(),
            idempotencyKey,
            idCampanha,
            idDoador,
            valorDoacao,
            StatusIntencaoDoacao.Pendente));
    }
}