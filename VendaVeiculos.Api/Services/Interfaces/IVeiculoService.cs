using VendaVeiculos.Api.DTOs;

namespace VendaVeiculos.Api.Services.Interfaces;

public interface IVeiculoService
{
    Task<List<VeiculoSaidaDto>> ObterTodosAsync();
    Task<VeiculoSaidaDto?> ObterPorIdAsync(int id);
    Task<(VeiculoSaidaDto? Dados, string? Erro)> CriarAsync(VeiculoEntradaDto dto);
    Task<(bool Sucesso, string? Erro)> AtualizarAsync(int id, VeiculoEntradaDto dto);
    Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
}