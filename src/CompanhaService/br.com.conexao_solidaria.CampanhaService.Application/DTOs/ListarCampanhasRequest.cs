using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Application.DTOs;

public class ListarCampanhasRequest : PaginacaoRequest
{
    public string? Busca { get; init; }

    public StatusCampanha? Status { get; init; }
}