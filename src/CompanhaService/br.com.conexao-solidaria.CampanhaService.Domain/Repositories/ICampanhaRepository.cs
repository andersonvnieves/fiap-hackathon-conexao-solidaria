using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;

namespace br.com.conexao_solidaria.CampanhaService.Domain.Repositories;

public interface ICampanhaRepository
{
    Task AdicionarAsync(Campanha campanha, CancellationToken ct =  default);

    Task<(IList<Campanha> Itens, int TotalItens)> FiltrarAsync(
        StatusCampanha? status = null,
        string? busca = null,
        int pagina = 1,
        int tamanhoPagina = 20,
        string? ordenarPor = null,
        bool descendente = false,
        CancellationToken ct = default);
    Task<Campanha> ObterPorIdAsync(Guid campanhaId,  CancellationToken ct = default);
    Task AlterarAsync(Campanha campanha,  CancellationToken ct = default);
}