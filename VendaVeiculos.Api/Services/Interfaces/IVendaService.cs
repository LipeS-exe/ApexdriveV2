using VendaVeiculos.Api.DTOs;

namespace VendaVeiculos.Api.Services.Interfaces;

public interface IVendaService
{
    Task<List<VendaSaidaDto>> ObterTodasAsync();
    Task<VendaSaidaDto?> ObterPorIdAsync(int id);
    Task<(VendaSaidaDto? Dados, string? Erro)> RegistrarAsync(VendaEntradaDto dto);
}