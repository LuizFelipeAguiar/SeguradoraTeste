using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropostaService.Domain.Entities;

public class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("PROPOSTA");

        builder.Property(a => a.Id)
            .HasColumnName("ID")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(a => a.NumeroProposta)
            .HasColumnName("NUMERO_PROPOSTA")
            .IsRequired(false);

        builder.Property(a => a.NomeCliente)
            .HasColumnName("NOME_CLIENTE")
            .IsRequired(false)
            .HasMaxLength(200);

        builder.Property(a => a.DocumentoCliente)
            .HasColumnName("DOCUMENTO_CLIENTE")
            .IsRequired(false)
            .HasMaxLength(50);

        builder.Property(a => a.ValorSeguro)
            .HasColumnName("VALOR_SEGURO")
            .IsRequired(false);

        builder.Property(a => a.Status)
            .HasColumnName("STATUS")
            .IsRequired(false)
            .HasMaxLength(20);

        builder.Property(a => a.DataCriacao)
            .HasColumnName("DATA_CRIACAO")
            .IsRequired(false);

        builder.Property(a => a.DataAtualizacao)
            .HasColumnName("DATA_ATUALIZACAO")
            .IsRequired(false);
    }
}
