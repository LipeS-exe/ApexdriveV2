using VendaVeiculos.Api.DTOs;

namespace VendaVeiculos.Api.Services.Interfaces;

public interface IMarcaService
{
    Task<List<MarcaSaidaDto>> ObterTodosAsync();
    Task<MarcaSaidaDto?> ObterPorIdAsync(int id);
    Task<MarcaSaidaDto> CriarAsync(MarcaEntradaDto dto);
    Task<bool> AtualizarAsync(int id, MarcaEntradaDto dto);
    Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
}