namespace br.com.conexao_solidaria.CampanhaService.Application.DTOs;

public class CriarIntencaoDoacaoRequest
{
    public string IdempotencyKey { get; init; }
    public string IdCampanha { get; init; }
    public decimal ValorDoacao { get; init; }
}