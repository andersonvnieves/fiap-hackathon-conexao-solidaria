using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Application.DTOs;

public class CampanhaResponse
{
    public Guid Id { get; init; }
    public string Titulo { get; init; }
    public string Descricao { get; init; }
    public DateOnly DataInicio { get; init; }
    public DateOnly DataFim { get; init; }
    public decimal MetaFinanceira { get; init; }
    public StatusCampanha Status { get; init; }
    public decimal ValorTotalAcompanhado { get; init; }
}