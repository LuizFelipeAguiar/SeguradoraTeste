using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ContratacaoConfiguration : IEntityTypeConfiguration<Contratacao>
    {
        public void Configure(EntityTypeBuilder<Contratacao> builder)
        {

        builder.ToTable("CONTRATACAO");

        builder.Property(a => a.Id).HasColumnName("ID").ValueGeneratedOnAdd().IsRequired(true);

        builder.Property(a => a.PropostaId).HasColumnName("PROPOSTA_ID").IsRequired(true);

        builder.Property(a => a.DataContratacao).HasColumnName("DATA_CONTRATACAO").IsRequired(true);

        builder.Property(a => a.NumeroContrato).HasColumnName("NUMERO_CONTRATO").IsRequired(true);


    }
}
