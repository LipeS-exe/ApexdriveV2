using VendaVeiculos.Api.Models;

namespace VendaVeiculos.Api.Repositories.Interfaces;

public interface IMarcaRepository
{
    Task<List<Marca>> ObterTodosAsync();
    Task<Marca?> ObterPorIdAsync(int id);
    Task<bool> TemVeiculosAsync(int marcaId);
    Task CriarAsync(Marca marca);
    Task AtualizarAsync(Marca marca);
    Task ExcluirAsync(Marca marca);
}