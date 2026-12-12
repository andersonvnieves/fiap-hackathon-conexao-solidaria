using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;

namespace br.com.conexao_solidaria.UsuarioService.Domain.Repositories;

public interface IUsuarioRepository
{
    Task AdicionarAsync(Usuario usuario, CancellationToken ct =  default);
    Task<Usuario> ObterPorIdentityIdAsync(string identityId, CancellationToken ct = default);
    Task<Usuario> ObterPorIdAsync(Guid usuarioId,  CancellationToken ct = default);
    Task AlterarAsync(Usuario usuario,  CancellationToken ct = default);
}