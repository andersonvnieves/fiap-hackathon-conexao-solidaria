using System;
using System.Collections.Generic;
using System.Text;

namespace br.com.conexao_solidaria.UsuarioService.Domain.Common
{
    public record Erro(
        string Codigo,
        string Mensagem
    );
}
