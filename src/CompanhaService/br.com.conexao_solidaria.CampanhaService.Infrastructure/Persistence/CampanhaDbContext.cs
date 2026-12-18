using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence;

public class CampanhaDbContext : DbContext
{
    public CampanhaDbContext(DbContextOptions<CampanhaDbContext> options) : base(options) 
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new CampanhaConfiguration());
        modelBuilder.ApplyConfiguration(new IntencaoDoacaoConfigurations());
    }
    
    public DbSet<Campanha> Campanhas { get; set; }
    public DbSet<IntencaoDoacao> IntencoesDoacao { get; set; }
}