using br.com.conexao_solidaria.CampanhaService.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Configurations;

public class CampanhaConfiguration : IEntityTypeConfiguration<Campanha>
{
    public void Configure(EntityTypeBuilder<Campanha> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(u => u.Titulo)
            .IsRequired()
            .HasColumnName("TITULO")
            .HasMaxLength(100);
        builder.Property(u => u.Descricao)
            .IsRequired()
            .HasColumnName("DESCRICAO")
            .HasMaxLength(1000);
        builder.Property(u => u.DataInicio)
            .HasColumnName("DATA_INICIO")
            .IsRequired();
        builder.Property(u => u.DataFim)
            .HasColumnName("DATA_FIM")
            .IsRequired();
        builder.Property(u => u.MetaFinanceira)
            .HasColumnName("META_FINANCEIRA")
            .IsRequired();
        builder.Property(u => u.Status)
            .HasConversion<string>()
            .HasColumnName("STATUS_CAMPANHA")
            .IsRequired();
    }
}