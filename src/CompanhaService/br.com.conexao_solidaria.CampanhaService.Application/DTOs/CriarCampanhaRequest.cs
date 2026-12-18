namespace br.com.conexao_solidaria.CampanhaService.Application.DTOs;

public class CriarCampanhaRequest
{
    public string Titulo { get; init; }
    public string Descricao { get; init; }
    public DateOnly DataInicio { get; init; }
    public DateOnly DataFim { get; init; }
    public decimal MetaFinanceira { get; init; }
}