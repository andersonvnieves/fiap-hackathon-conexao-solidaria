using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly UsuarioDbContext _context;

    public UsuarioRepository(UsuarioDbContext context, CancellationToken ct = default)
    {
        _context = context;
    }
    public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default)
    {
        _context.Usuarios.Add(usuario);
        return _context.SaveChangesAsync(ct);
    }

    public Task<Usuario> ObterPorIdentityIdAsync(string identityId,  CancellationToken ct = default)
    {
        return _context.Usuarios.FirstAsync(o => o.IdentityId == identityId, ct);
    }

    public Task<Usuario> ObterPorIdAsync(Guid usuarioId, CancellationToken ct = default)
    {
        return _context.Usuarios.FirstAsync(o => o.Id == usuarioId, ct);
    }

    public Task AlterarAsync(Usuario usuario,  CancellationToken ct = default)
    {
        _context.Entry(usuario).State = EntityState.Modified;
        return _context.SaveChangesAsync(ct);
    }
}