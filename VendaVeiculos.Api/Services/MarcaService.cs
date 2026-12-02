using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Services;

// Valida regras de Marca e converte Model <-> DTO
public class MarcaService(IMarcaRepository repo) : IMarcaService
{
    public async Task<List<MarcaSaidaDto>> ObterTodosAsync()
    {
        var lista = await repo.ObterTodosAsync();
        return lista.Select(m => new MarcaSaidaDto(m.Id, m.Nome)).ToList();
    }

    public async Task<MarcaSaidaDto?> ObterPorIdAsync(int id)
    {
        var marca = await repo.ObterPorIdAsync(id);
        return marca is null ? null : new MarcaSaidaDto(marca.Id, marca.Nome);
    }

    public async Task<MarcaSaidaDto> CriarAsync(MarcaEntradaDto dto)
    {
        var marca = new Marca { Nome = dto.Nome.Trim() };
        await repo.CriarAsync(marca);
        return new MarcaSaidaDto(marca.Id, marca.Nome);
    }

    public async Task<bool> AtualizarAsync(int id, MarcaEntradaDto dto)
    {
        var marca = await repo.ObterPorIdAsync(id);
        if (marca is null) return false;

        marca.Nome = dto.Nome.Trim();
        await repo.AtualizarAsync(marca);
        return true;
    }

    public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
    {
        var marca = await repo.ObterPorIdAsync(id);
        if (marca is null) return (false, "NOT_FOUND");

        // Regra: não excluir marca com veículos vinculados
        if (await repo.TemVeiculosAsync(id))
            return (false, "Não é possível excluir marca com veículos vinculados.");

        await repo.ExcluirAsync(marca);
        return (true, null);
    }
}