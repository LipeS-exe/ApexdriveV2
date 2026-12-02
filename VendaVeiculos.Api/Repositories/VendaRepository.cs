using Microsoft.EntityFrameworkCore;
using VendaVeiculos.Api.Data;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;

namespace VendaVeiculos.Api.Repositories;

// Acessa a tabela Vendas no SQLite
public class VendaRepository(AppDbContext db) : IVendaRepository
{
    public async Task<List<Venda>> ObterTodasAsync()
        => await db.Vendas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Veiculo)
            .ToListAsync();

    public async Task<Venda?> ObterPorIdAsync(int id)
        => await db.Vendas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Veiculo)
            .FirstOrDefaultAsync(v => v.Id == id);

    // Salva a venda e o veículo vendido em um único SaveChangesAsync
    public async Task RegistrarAsync(Venda venda, Veiculo veiculo)
    {
        await db.Vendas.AddAsync(venda);
        db.Veiculos.Update(veiculo);
        await db.SaveChangesAsync();
    }
}