namespace br.com.conexao_solidaria.CampanhaService.Application.DTOs;

public class PaginacaoRequest
{
    public int Pagina { get; init; } = 1;
    public int TamanhoPagina { get; init; } = 20;
    public string? OrdenarPor { get; init; }
    public bool Descendente { get; init; }
}
