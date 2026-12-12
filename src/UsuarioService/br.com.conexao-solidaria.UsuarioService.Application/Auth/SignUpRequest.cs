namespace br.com.conexao_solidaria.UsuarioService.Application.Auth;

public class SignUpRequest
{
    public string PrimeiroNome { get; set; }
    public string Sobrenome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
}