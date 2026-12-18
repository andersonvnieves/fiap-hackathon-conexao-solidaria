using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Configurations;

public class IntencaoDoacaoConfigurations : IEntityTypeConfiguration<IntencaoDoacao>
{
    public void Configure(EntityTypeBuilder<IntencaoDoacao> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(u => u.IdempotencyKey)
            .IsRequired()
            .HasColumnName("IDEMPOTENCY_KEY");
        builder.Property(u => u.IdCampanha)
            .IsRequired()
            .HasColumnName("ID_CAMPANHA");;
        builder.Property(u => u.IdDoador)
            .HasColumnName("ID_DOADOR")
            .IsRequired();
        builder.Property(u => u.ValorDoacao)
            .HasColumnName("VALOR_DOACAO")
            .IsRequired();
        builder.Property(u => u.Status)
            .HasConversion<string>()
            .HasColumnName("STATUS_INTENCAO_DOACAO")
            .IsRequired();
        builder.Property(u => u.Timestamp)
            .HasColumnName("TIMESTAMP")
            .IsRequired();
        builder.HasIndex(u => u.IdempotencyKey).IsUnique();
    }
}