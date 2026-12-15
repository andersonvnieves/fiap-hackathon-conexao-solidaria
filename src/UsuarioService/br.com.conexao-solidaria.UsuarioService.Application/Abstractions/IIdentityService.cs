using System;
using System.Collections.Generic;
using System.Text;

namespace br.com.conexao_solidaria.UsuarioService.Application.Abstractions
{
    public interface IIdentityService
    {
        Task<string> CriarUsuarioAsync(string email, string password, string role);
        Task<string> AutenticarUsuarioAsync(string email, string password);
        bool UsuarioEstaAutenticadoAsync();
        IEnumerable<string> ObterRolesDeUsuarioAutenticadoAsync();

        Task TrocarRoleDeUsuarioAsync(string identityUserId, string role);
    }
}
