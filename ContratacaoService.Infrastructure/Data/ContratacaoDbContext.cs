using ContratacaoService.Domain;
using Microsoft.EntityFrameworkCore;


namespace ContratacaoService.Infrastructure.Data
{
    public class ContratacaoDbContext : DbContext
    {
        public ContratacaoDbContext(DbContextOptions<ContratacaoDbContext> options) : base(options) { }

        public DbSet<Contratacao> Contracao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.UseCollation("BINARY_CI");

            modelBuilder
                .ApplyConfiguration(new ContratacaoConfiguration());
        }
    }
}