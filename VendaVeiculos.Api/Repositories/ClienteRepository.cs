using Microsoft.EntityFrameworkCore;
using VendaVeiculos.Api.Data;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;

namespace VendaVeiculos.Api.Repositories;

// Acessa a tabela Clientes no SQLite
public class ClienteRepository(AppDbContext db) : IClienteRepository
{
    public async Task<List<Cliente>> ObterTodosAsync()
        => await db.Clientes.AsNoTracking().ToListAsync();

    public async Task<Cliente?> ObterPorIdAsync(int id)
        => await db.Clientes.FindAsync(id);

    // Evita apagar cliente que já tem vendas
    public async Task<bool> TemVendasAsync(int clienteId)
        => await db.Vendas.AnyAsync(v => v.ClienteId == clienteId);

    public async Task CriarAsync(Cliente cliente)
    {
        await db.Clientes.AddAsync(cliente);
        await db.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        db.Clientes.Update(cliente);
        await db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Cliente cliente)
    {
        db.Clientes.Remove(cliente);
        await db.SaveChangesAsync();
    }
}