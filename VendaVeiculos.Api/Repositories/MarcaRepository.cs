using Microsoft.EntityFrameworkCore;
using VendaVeiculos.Api.Data;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;

namespace VendaVeiculos.Api.Repositories;

// Acessa a tabela Marcas no SQLite
public class MarcaRepository(AppDbContext db) : IMarcaRepository
{
    public async Task<List<Marca>> ObterTodosAsync()
        => await db.Marcas.AsNoTracking().ToListAsync();

    public async Task<Marca?> ObterPorIdAsync(int id)
        => await db.Marcas.FindAsync(id);

    // Evita apagar marca com veículos vinculados
    public async Task<bool> TemVeiculosAsync(int marcaId)
        => await db.Veiculos.AnyAsync(v => v.MarcaId == marcaId);

    public async Task CriarAsync(Marca marca)
    {
        await db.Marcas.AddAsync(marca);
        await db.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Marca marca)
    {
        db.Marcas.Update(marca);
        await db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Marca marca)
    {
        db.Marcas.Remove(marca);
        await db.SaveChangesAsync();
    }
}