using VendaVeiculos.Api.Models;

namespace VendaVeiculos.Api.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> ObterTodosAsync();
    Task<Cliente?> ObterPorIdAsync(int id);
    Task<bool> TemVendasAsync(int clienteId);
    Task CriarAsync(Cliente cliente);
    Task AtualizarAsync(Cliente cliente);
    Task ExcluirAsync(Cliente cliente);
}