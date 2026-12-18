using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;

namespace br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Repositories;

public class IntencaoDoacaoRepository : IIntencaoDoacaoRepository
{
    private readonly CampanhaDbContext _context;

    public IntencaoDoacaoRepository(CampanhaDbContext context)
    {
        _context = context;
    }
    
    public Task AdicionarAsync(IntencaoDoacao intencaoDoacao, CancellationToken ct = default)
    {
        _context.IntencoesDoacao.Add(intencaoDoacao);
        return _context.SaveChangesAsync(ct);
    }
}