using br.com.conexao_solidaria.UsuarioService.Application.Abstractions;
using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace br.com.conexao_solidaria.UsuarioService.Infrastructure.Services
{
    public class JwtTokenService : ITokenService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IOptions<JwtTokenSettings> _settings;

        public JwtTokenService(UserManager<IdentityUser> userManager, IOptions<JwtTokenSettings> settings)
        {
            _userManager = userManager;
            _settings = settings;
        }

        public async Task<string> GerarTokenAsync(Usuario usuario)
        {
            var identityUser = await _userManager.FindByIdAsync(usuario.IdentityId);
            if (identityUser is null)
                throw new ApplicationException("Usuário não encontrado no Identity.");

            var claims = new List<Claim>()
            {
                new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new(JwtRegisteredClaimNames.Name, usuario.Nome.NomeCompelto),
                new(JwtRegisteredClaimNames.Email, usuario.Email.Valor),
            };

            var roles = await _userManager.GetRolesAsync(identityUser);
            claims.AddRange(roles.Select(role => new Claim("role", role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Value.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _settings.Value.Issuer,
                audience: _settings.Value.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_settings.Value.TokenTtlInMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
