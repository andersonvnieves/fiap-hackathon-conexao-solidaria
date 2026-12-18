namespace br.com.conexao_solidaria.CampanhaService.Application.DTOs;

public class IntencaoDoacaoResponse
{
    public Guid Id { get; init; }
    public Guid IdCampanha { get; init; }
    public Guid IdDoador { get; init; }
    public decimal ValorDoacao { get; init; }
    public DateTime Timestamp { get; init; }
}