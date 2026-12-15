using br.com.conexao_solidaria.UsuarioService.Domain.Enums;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace br.com.conexao_solidaria.UsuarioService.WebAPI.SetUp;

public static class AplicadorDeMigrations
{
    public static async Task InicializarBancoDeDadosAsync(this WebApplication app)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        var maximoTentativas = 10;
        var delay = TimeSpan.FromSeconds(5);

        for (int i = 0; i < maximoTentativas; i++)
        {
            try
            {
                logger.LogInformation("Tentando aplicas as DB Migrations (Tentativa {Attempt}/{Max})...", i + 1, maximoTentativas);                    
                using (var scope = app.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<UsuarioDbContext>();
                    await dbContext.Database.MigrateAsync();
                }

                logger.LogInformation("Migrations aplicadas com sucesso.");
                logger.LogInformation("Iniciando SeedRoles...");
                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    var configuration = services.GetRequiredService<IConfiguration>();
                    await SeedRoles(services, configuration);                    
                }
                logger.LogInformation("SeedRoles aplicado com sucesso.");

                break;
            }
            catch (Exception ex)
            {
                if (i == maximoTentativas - 1)
                {
                    logger.LogError(ex, "Número máximo de tentativas atingido, falha ao rodar Migrations");
                    throw;
                }

                logger.LogWarning(ex, "Falha ao conectar no servidor SQL. Tentando novamente em {Seconds} segundos.", delay.TotalSeconds);
                await Task.Delay(delay);
            }
        }
    }

    private static async Task SeedRoles(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        string[] roles = { PerfilContaUsuario.Gestor.ToString(), PerfilContaUsuario.Doador.ToString() };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}