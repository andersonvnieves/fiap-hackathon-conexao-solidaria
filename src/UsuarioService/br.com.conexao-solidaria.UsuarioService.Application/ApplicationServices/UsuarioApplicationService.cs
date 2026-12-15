using br.com.conexao_solidaria.UsuarioService.Application.DTOs;
using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Domain.Common;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace br.com.conexao_solidaria.UsuarioService.Application.ApplicationServices
{
    public class UsuarioApplicationService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ILogger<UsuarioApplicationService> _logger;

        public UsuarioApplicationService(IUsuarioRepository usuarioRepository, ILogger<UsuarioApplicationService> logger)
        {
            _usuarioRepository = usuarioRepository;
            _logger = logger;
        }

        public async Task<Resultado<UsuarioResponse>> ObterUsuarioPorId(string usuarioId, CancellationToken ct = default)
        {
            var resultado = Usuario.ValidarUsuarioId(usuarioId);
            if (!resultado.EhSucesso)
            {
                return Resultado<UsuarioResponse>.Falha(resultado.Erros);
            }

            try
            {
                var usuario = await _usuarioRepository.ObterPorIdAsync(resultado.Valor, ct);
                return Resultado<UsuarioResponse>.Sucesso(new UsuarioResponse()
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome.NomeCompelto,
                    Email = usuario.Email.Valor,
                    Cpf = usuario.Cpf.Numero
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return Resultado<UsuarioResponse>.Falha(new Erro("", "Erro ao recuperar usuário."));
            }            
        }
    }
}
