using br.com.conexao_solidaria.UsuarioService.Application.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace br.com.conexao_solidaria.UsuarioService.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SIGN_IN_MENSAGEM_DE_ERRO = "Email ou Senha incorretos.";

        public IdentityService(UserManager<IdentityUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> CriarUsuarioAsync(string email, string password, string role)
        {
            var identityUser = new IdentityUser()
            {
                UserName = email,
                Email = email,
            };

            var result = await _userManager.CreateAsync(identityUser, password);
            if (!result.Succeeded)
            {
                var erros = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new ApplicationException($"Erro ao criar usuário: {erros}");
            }

            var roleResult = await _userManager.AddToRoleAsync(identityUser, role);
            if (!roleResult.Succeeded)
            {
                var erros = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new ApplicationException($"Erro ao atribuir role ao usuário: {erros}");
            }

            return identityUser.Id;
        }

        public async Task<string> AutenticarUsuarioAsync(string email, string password)
        {
            var identityUser = await _userManager.FindByEmailAsync(email);
            if (identityUser == null)
                throw new ApplicationException(SIGN_IN_MENSAGEM_DE_ERRO);

            var isPasswordValid = await _userManager.CheckPasswordAsync(identityUser, password);
            if (!isPasswordValid)
                throw new ApplicationException(SIGN_IN_MENSAGEM_DE_ERRO);

            return identityUser.Id;
        }

        public bool UsuarioEstaAutenticadoAsync()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }

        public IEnumerable<string> ObterRolesDeUsuarioAutenticadoAsync()
        {
            return _httpContextAccessor.HttpContext?.User?.FindAll("role").Select(x => x.Value) ?? [];
        }

        public async Task TrocarRoleDeUsuarioAsync(string identityUserId, string role)
        {
            var usuario = await _userManager.FindByIdAsync(identityUserId);
            if (usuario == null)
                throw new ApplicationException("Usuário nao encontrado.");

            var roleAtual = await _userManager.GetRolesAsync(usuario);
            if (roleAtual.Any())
            {
                var resultadoRemoverRole = await _userManager.RemoveFromRolesAsync(usuario, roleAtual);
                if (!resultadoRemoverRole.Succeeded)
                {
                    var errors = string.Join(", ", resultadoRemoverRole.Errors.Select(e => e.Description));
                    throw new ApplicationException($"Erro ao remover roles: {errors}");
                }
            }

            var resultadoAdicionarRole = await _userManager.AddToRoleAsync(usuario, role);
            if (!resultadoAdicionarRole.Succeeded)
            {
                var errors = string.Join(", ", resultadoAdicionarRole.Errors.Select(e => e.Description));
                throw new ApplicationException($"Erro ao adicionar roles: {errors}");
            }
        }
    }
}
