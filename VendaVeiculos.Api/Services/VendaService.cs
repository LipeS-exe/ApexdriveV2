using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Services;

// Valida regras de Venda, marca veículo como vendido e converte DTO
public class VendaService(
    IVendaRepository vendaRepo,
    IClienteRepository clienteRepo,
    IVeiculoRepository veiculoRepo) : IVendaService
{
    public async Task<List<VendaSaidaDto>> ObterTodasAsync()
    {
        var lista = await vendaRepo.ObterTodasAsync();
        return lista.Select(ParaSaidaDto).ToList();
    }

    public async Task<VendaSaidaDto?> ObterPorIdAsync(int id)
    {
        var venda = await vendaRepo.ObterPorIdAsync(id);
        return venda is null ? null : ParaSaidaDto(venda);
    }

    public async Task<(VendaSaidaDto? Dados, string? Erro)> RegistrarAsync(VendaEntradaDto dto)
    {
        // Regra: valor da venda maior que zero
        if (dto.ValorVenda <= 0)
            return (null, "O valor da venda deve ser maior que zero.");

        // Regra: cliente e veículo devem existir
        var cliente = await clienteRepo.ObterPorIdAsync(dto.ClienteId);
        if (cliente is null)
            return (null, "Cliente informado não existe.");

        var veiculo = await veiculoRepo.ObterPorIdAsync(dto.VeiculoId);
        if (veiculo is null)
            return (null, "Veículo informado não existe.");

        // Regra: não vender veículo já vendido
        if (veiculo.Vendido)
            return (null, "Este veículo já foi vendido.");

        var venda = new Venda
        {
            DataVenda = DateTime.UtcNow,
            ValorVenda = dto.ValorVenda,
            ClienteId = dto.ClienteId,
            VeiculoId = dto.VeiculoId
        };

        // Marca veículo como vendido e salva venda + veículo em um único SaveChangesAsync
        veiculo.Vendido = true;
        await vendaRepo.RegistrarAsync(venda, veiculo);

        venda.Cliente = cliente;
        venda.Veiculo = veiculo;
        return (ParaSaidaDto(venda), null);
    }

    private static VendaSaidaDto ParaSaidaDto(Venda v)
        => new(
            v.Id,
            v.DataVenda,
            v.ValorVenda,
            v.ClienteId,
            v.Cliente?.Nome ?? string.Empty,
            v.VeiculoId,
            v.Veiculo?.Modelo ?? string.Empty
        );
}