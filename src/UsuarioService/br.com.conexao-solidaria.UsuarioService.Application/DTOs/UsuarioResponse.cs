namespace br.com.conexao_solidaria.UsuarioService.Application.DTOs
{
    public class UsuarioResponse
    {
        public Guid Id { get; set; }
        public required string Nome { get; set; }
        public required string Email { get; set; }
        public required string Cpf { get; set; }
    }
}
