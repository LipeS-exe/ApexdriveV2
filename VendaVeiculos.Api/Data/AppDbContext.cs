using Microsoft.EntityFrameworkCore;
using VendaVeiculos.Api.Models;

namespace VendaVeiculos.Api.Data;

// Ponte entre as classes C# (Models) e o banco de dados SQLite
public class AppDbContext : DbContext // O DbContext é o Entity Framework Core que representa o ORM - Oriented Relational Mapper
{
    // Recebe as opções de conexão injetadas pelo Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Cada DbSet representa uma tabela no SQLite
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venda> Vendas => Set<Venda>();

    // Configuração dos relacionamentos via Fluent API
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1:N -> Marca possui vários Veiculos (Restrict impede apagar marca com carros)
        modelBuilder.Entity<Veiculo>()
            .HasOne(v => v.Marca)
            .WithMany(m => m.Veiculos)
            .HasForeignKey(v => v.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);

        // 1:N -> Cliente possui várias Vendas (Restrict impede apagar cliente com vendas)
        modelBuilder.Entity<Venda>()
            .HasOne(v => v.Cliente)
            .WithMany(c => c.Vendas)
            .HasForeignKey(v => v.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // 1:1 -> Venda se refere a um Veiculo, e um Veiculo tem no máximo uma Venda
        modelBuilder.Entity<Venda>()
            .HasOne(v => v.Veiculo)
            .WithOne(ve => ve.Venda)
            .HasForeignKey<Venda>(v => v.VeiculoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}