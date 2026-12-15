using System.ComponentModel.DataAnnotations;

namespace br.com.conexao_solidaria.UsuarioService.Application.DTOs;

public class SignInRequest
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Senha { get; set; }
}