using VendaVeiculos.Api.DTOs;

namespace VendaVeiculos.Api.Services.Interfaces;

public interface IClienteService
{
    Task<List<ClienteSaidaDto>> ObterTodosAsync();
    Task<ClienteSaidaDto?> ObterPorIdAsync(int id);
    Task<ClienteSaidaDto> CriarAsync(ClienteEntradaDto dto);
    Task<bool> AtualizarAsync(int id, ClienteEntradaDto dto);
    Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id);
}