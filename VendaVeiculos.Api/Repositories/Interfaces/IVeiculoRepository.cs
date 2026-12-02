using VendaVeiculos.Api.Models;

namespace VendaVeiculos.Api.Repositories.Interfaces;

public interface IVeiculoRepository
{
    Task<List<Veiculo>> ObterTodosAsync();
    Task<Veiculo?> ObterPorIdAsync(int id);
    Task<bool> TemVendaAsync(int veiculoId);
    Task CriarAsync(Veiculo veiculo);
    Task AtualizarAsync(Veiculo veiculo);
    Task ExcluirAsync(Veiculo veiculo);
}