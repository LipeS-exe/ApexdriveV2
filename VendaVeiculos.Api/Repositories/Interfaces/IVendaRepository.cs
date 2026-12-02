using VendaVeiculos.Api.Models;

namespace VendaVeiculos.Api.Repositories.Interfaces;

public interface IVendaRepository
{
    Task<List<Venda>> ObterTodasAsync();
    Task<Venda?> ObterPorIdAsync(int id);
    Task RegistrarAsync(Venda venda, Veiculo veiculo);
}