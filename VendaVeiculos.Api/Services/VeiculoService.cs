using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Services;

// Valida regras de Veiculo e converte Model <-> DTO
public class VeiculoService(IVeiculoRepository repo, IMarcaRepository marcaRepo) : IVeiculoService
{
    public async Task<List<VeiculoSaidaDto>> ObterTodosAsync()
    {
        var lista = await repo.ObterTodosAsync();
        return lista.Select(ParaSaidaDto).ToList();
    }

    public async Task<VeiculoSaidaDto?> ObterPorIdAsync(int id)
    {
        var veiculo = await repo.ObterPorIdAsync(id);
        return veiculo is null ? null : ParaSaidaDto(veiculo);
    }

    public async Task<(VeiculoSaidaDto? Dados, string? Erro)> CriarAsync(VeiculoEntradaDto dto)
    {
        // Regra: preço maior que zero e marca existente
        if (dto.Preco <= 0)
            return (null, "O preço do veículo deve ser maior que zero.");

        var marca = await marcaRepo.ObterPorIdAsync(dto.MarcaId);
        if (marca is null)
            return (null, "Marca informada não existe.");

        var veiculo = new Veiculo
        {
            Modelo = dto.Modelo.Trim(),
            Ano = dto.Ano,
            Preco = dto.Preco,
            Vendido = false,
            MarcaId = dto.MarcaId
        };

        await repo.CriarAsync(veiculo);
        veiculo.Marca = marca;
        return (ParaSaidaDto(veiculo), null);
    }

    public async Task<(bool Sucesso, string? Erro)> AtualizarAsync(int id, VeiculoEntradaDto dto)
    {
        var veiculo = await repo.ObterPorIdAsync(id);
        if (veiculo is null) return (false, "NOT_FOUND");

        if (dto.Preco <= 0)
            return (false, "O preço do veículo deve ser maior que zero.");

        var marca = await marcaRepo.ObterPorIdAsync(dto.MarcaId);
        if (marca is null)
            return (false, "Marca informada não existe.");

        veiculo.Modelo = dto.Modelo.Trim();
        veiculo.Ano = dto.Ano;
        veiculo.Preco = dto.Preco;
        veiculo.MarcaId = dto.MarcaId;

        await repo.AtualizarAsync(veiculo);
        return (true, null);
    }

    public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
    {
        var veiculo = await repo.ObterPorIdAsync(id);
        if (veiculo is null) return (false, "NOT_FOUND");

        // Regra: não excluir veículo vendido
        if (veiculo.Vendido || await repo.TemVendaAsync(id))
            return (false, "Não é possível excluir um veículo vendido.");

        await repo.ExcluirAsync(veiculo);
        return (true, null);
    }

    private static VeiculoSaidaDto ParaSaidaDto(Veiculo v)
        => new(v.Id, v.Modelo, v.Ano, v.Preco, v.Vendido, v.MarcaId, v.Marca?.Nome ?? string.Empty);
}