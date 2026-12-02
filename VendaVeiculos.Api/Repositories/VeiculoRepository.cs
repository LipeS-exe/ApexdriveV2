using Microsoft.EntityFrameworkCore;
using VendaVeiculos.Api.Data;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;

namespace VendaVeiculos.Api.Repositories;

// Acessa a tabela Veiculos no SQLite
public class VeiculoRepository(AppDbContext db) : IVeiculoRepository
{
    // Include carrega a Marca junto para exibir o nome no DTO
    public async Task<List<Veiculo>> ObterTodosAsync()
        => await db.Veiculos.AsNoTracking().Include(v => v.Marca).ToListAsync();

    public async Task<Veiculo?> ObterPorIdAsync(int id)
        => await db.Veiculos.Include(v => v.Marca).FirstOrDefaultAsync(v => v.Id == id);

    // Evita apagar veículo que já tem venda
    public async Task<bool> TemVendaAsync(int veiculoId)
        => await db.Vendas.AnyAsync(v => v.VeiculoId == veiculoId);

    public async Task CriarAsync(Veiculo veiculo)
    {
        await db.Veiculos.AddAsync(veiculo);
        await db.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Veiculo veiculo)
    {
        db.Veiculos.Update(veiculo);
        await db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Veiculo veiculo)
    {
        db.Veiculos.Remove(veiculo);
        await db.SaveChangesAsync();
    }
}