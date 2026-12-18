using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Repositories;

public class CampanhaRepository : ICampanhaRepository
{
    private readonly CampanhaDbContext _context;

    public CampanhaRepository(CampanhaDbContext context)
    {
        _context = context;
    }
    
    public Task AdicionarAsync(Campanha campanha, CancellationToken ct = default)
    {
        _context.Campanhas.Add(campanha);
        return _context.SaveChangesAsync(ct);
    }

    public async Task<(IList<Campanha> Itens, int TotalItens)> FiltrarAsync(
        StatusCampanha? status = null,
        string? busca = null,
        int pagina = 1,
        int tamanhoPagina = 20,
        string? ordenarPor = null,
        bool descendente = false,
        CancellationToken ct = default)
    {
        pagina = Math.Max(1, pagina);
        tamanhoPagina = Math.Clamp(tamanhoPagina, 1, 100);

        IQueryable<Campanha> query = _context.Campanhas.AsNoTracking();

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = $"%{busca.Trim()}%";
            query = query.Where(c => EF.Functions.Like(c.Titulo, termo));
        }

        var totalItens = await query.CountAsync(ct);

        query = (ordenarPor?.ToLowerInvariant(), descendente) switch
        {
            ("titulo", true) => query.OrderByDescending(c => c.Titulo).ThenByDescending(c => c.Id),
            ("titulo", false) => query.OrderBy(c => c.Titulo).ThenBy(c => c.Id),
            ("metafinanceira", true) => query.OrderByDescending(c => c.MetaFinanceira).ThenByDescending(c => c.Id),
            ("metafinanceira", false) => query.OrderBy(c => c.MetaFinanceira).ThenBy(c => c.Id),
            ("datainicio", true) => query.OrderByDescending(c => c.DataInicio).ThenByDescending(c => c.Id),
            ("datainicio", false) => query.OrderBy(c => c.DataInicio).ThenBy(c => c.Id),
            (_, true) => query.OrderByDescending(c => c.Id),
            _ => query.OrderBy(c => c.Id)
        };

        var itens = await query
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(ct);

        return (itens, totalItens);
    }

    public async Task<Campanha> ObterPorIdAsync(Guid campanhaId, CancellationToken ct = default)
    {
        return await _context.Campanhas.FirstAsync(o => o.Id == campanhaId, ct);
    }

    public Task AlterarAsync(Campanha campanha, CancellationToken ct = default)
    {
        _context.Entry(campanha).State = EntityState.Modified;
        return _context.SaveChangesAsync(ct);
    }
}