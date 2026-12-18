using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;

namespace br.com.conexao_solidaria.CampanhaService.Domain.Repositories;

public interface IIntencaoDoacaoRepository
{
    Task AdicionarAsync(IntencaoDoacao intencaoDoacao, CancellationToken ct = default);
}
