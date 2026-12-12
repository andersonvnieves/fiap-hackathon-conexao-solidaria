using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence;

public class UsuarioDbContext : IdentityDbContext<IdentityUser>
{
    public UsuarioDbContext(DbContextOptions<UsuarioDbContext> options) : base(options) 
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
    }
    
    public DbSet<Usuario> Usuarios { get; set; }
}