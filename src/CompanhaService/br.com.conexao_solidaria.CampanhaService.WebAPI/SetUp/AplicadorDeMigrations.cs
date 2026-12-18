using br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace br.com.conexao_solidaria.CampanhaService.WebAPI.SetUp;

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
                    var dbContext = scope.ServiceProvider.GetRequiredService<CampanhaDbContext>();
                    await dbContext.Database.MigrateAsync();
                }

                logger.LogInformation("Migrations aplicadas com sucesso.");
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
}