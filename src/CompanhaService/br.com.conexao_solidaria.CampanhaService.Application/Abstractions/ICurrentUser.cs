namespace br.com.conexao_solidaria.CampanhaService.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
    string Name { get; }
    string Email { get; }
}