using br.com.conexao_solidaria.UsuarioService.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasKey(x => x.Id);
        builder.OwnsOne(u => u.Nome, name =>
        {
            name.Property(n => n.PrimeiroNome)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("PRIMEIRO_NOME");
            name.Property(n => n.Sobrenome)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("SOBRENOME");
        });
        builder.OwnsOne(u => u.Cpf, cpf =>
        {
            cpf.Property(e => e.Numero)
                .IsRequired()
                .HasColumnName("CPF")
                .HasMaxLength(11);
        });
        builder.OwnsOne(u => u.Email, email =>
        {
            email.Property(e => e.Valor)
                .IsRequired()
                .HasMaxLength(254)
                .HasColumnName("EMAIL");
        });
        builder.Property(u => u.StatusContaUsuario)
            .HasConversion<string>()
            .HasColumnName("STATUS_CONTA_USUARIO")
            .IsRequired();
        builder.Property(u => u.IdentityId)
            .IsRequired()
            .HasColumnName("IDENTITY_ID")
            .HasMaxLength(100);
        builder.Property(u => u.DataCriacao)
            .HasColumnName("DATA_CRIACAO")
            .IsRequired();
        builder.Property(u => u.PerfilContaUsuario)
            .HasConversion<string>()
            .HasColumnName("PERFIL_CONTA_USUARIO")
            .IsRequired();
        
        builder.HasIndex(u => u.IdentityId).IsUnique();
    }
}