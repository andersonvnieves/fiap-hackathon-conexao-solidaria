using System.ComponentModel.DataAnnotations;

namespace br.com.conexao_solidaria.UsuarioService.Application.DTOs;

public class SignUpRequest
{
    [Required]
    public required string PrimeiroNome { get; set; }

    [Required]
    public required string Sobrenome { get; set; }

    [Required]
    public required string Cpf { get; set; }

    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Senha { get; set; }
}