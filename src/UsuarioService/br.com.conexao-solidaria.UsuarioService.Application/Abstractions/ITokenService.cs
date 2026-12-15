using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using System;
using System.Collections.Generic;
using System.Text;

namespace br.com.conexao_solidaria.UsuarioService.Application.Abstractions
{
    public interface ITokenService
    {
        Task<string> GerarTokenAsync(Usuario usuario);
    }
}
