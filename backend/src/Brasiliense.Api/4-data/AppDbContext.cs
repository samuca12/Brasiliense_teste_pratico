using Brasiliense.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brasiliense.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cidade> Cidades => Set<Cidade>();
    public DbSet<Edificio> Edificios => Set<Edificio>();
    public DbSet<Apartamento> Apartamentos => Set<Apartamento>();
    public DbSet<PagamentoCondominio> Pagamentos => Set<PagamentoCondominio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cidade>(entity =>
        {
            entity.ToTable("TABELA_CIDADE");
            entity.HasKey(item => item.CodigoCidade);
            entity.Property(item => item.CodigoCidade).HasColumnName("CODIGO_CIDADE").ValueGeneratedNever();
            entity.Property(item => item.NomeCidade).HasColumnName("NOME_CIDADE").HasColumnType("varchar(50)").HasMaxLength(50).IsRequired();
            entity.Property(item => item.Estado).HasColumnName("ESTADO").HasColumnType("char(2)").HasMaxLength(2).IsRequired();
        });

        modelBuilder.Entity<Edificio>(entity =>
        {
            entity.ToTable("TABELA_EDIFICIO");
            entity.HasKey(item => item.CodigoEdificio);
            entity.Property(item => item.CodigoEdificio).HasColumnName("CODIGO_EDIFICIO").ValueGeneratedNever();
            entity.Property(item => item.NomeEdificio).HasColumnName("NOME_EDIFICIO").HasColumnType("varchar(50)").HasMaxLength(50).IsRequired();
            entity.Property(item => item.Andares).HasColumnName("ANDARES").IsRequired();
            entity.Property(item => item.CodigoCidade).HasColumnName("CODIGO_CIDADE").IsRequired();
            entity.HasOne(item => item.Cidade).WithMany(item => item.Edificios).HasForeignKey(item => item.CodigoCidade).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Apartamento>(entity =>
        {
            entity.ToTable("TABELA_APARTAMENTO");
            entity.HasKey(item => item.CodigoApartamento);
            entity.Property(item => item.CodigoApartamento).HasColumnName("CODIGO_APARTAMENTO").ValueGeneratedNever();
            entity.Property(item => item.CodigoEdificio).HasColumnName("CODIGO_EDIFICIO").IsRequired();
            entity.Property(item => item.Metragem).HasColumnName("METRAGEM").HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(item => item.Andar).HasColumnName("ANDAR").IsRequired();
            entity.Property(item => item.NumeroQuartos).HasColumnName("NUMERO_QUARTOS").IsRequired();
            entity.HasOne(item => item.Edificio).WithMany(item => item.Apartamentos).HasForeignKey(item => item.CodigoEdificio).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PagamentoCondominio>(entity =>
        {
            entity.ToTable("TABELA_PAGAMENTOS_CONDOMINIO");
            entity.HasKey(item => item.CodigoPagamento);
            entity.Property(item => item.CodigoPagamento).HasColumnName("CODIGO_PAGAMENTO").ValueGeneratedNever();
            entity.Property(item => item.CodigoApartamento).HasColumnName("CODIGO_APARTAMENTO").IsRequired();
            entity.Property(item => item.DataPagamento).HasColumnName("DATA_PAGAMENTO").HasColumnType("datetime").IsRequired();
            entity.Property(item => item.ValorPagamento).HasColumnName("VALOR_PAGAMENTO").HasColumnType("decimal(18,2)").IsRequired();
            entity.HasOne(item => item.Apartamento).WithMany(item => item.Pagamentos).HasForeignKey(item => item.CodigoApartamento).OnDelete(DeleteBehavior.Restrict);
        });
    }
}