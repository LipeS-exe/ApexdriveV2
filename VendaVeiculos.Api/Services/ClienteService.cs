using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Models;
using VendaVeiculos.Api.Repositories.Interfaces;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Services;

// Valida regras de Cliente e converte Model <-> DTO
public class ClienteService(IClienteRepository repo) : IClienteService // Implementa a interface IClienteService, que define os métodos que o controller pode chamar.
{
    public async Task<List<ClienteSaidaDto>> ObterTodosAsync()
    {
        var lista = await repo.ObterTodosAsync();
        return lista.Select(c => new ClienteSaidaDto(c.Id, c.Nome, c.Cpf, c.Email)).ToList();
    }

    public async Task<ClienteSaidaDto?> ObterPorIdAsync(int id)
    {
        var c = await repo.ObterPorIdAsync(id);
        return c is null ? null : new ClienteSaidaDto(c.Id, c.Nome, c.Cpf, c.Email);
    }

    public async Task<ClienteSaidaDto> CriarAsync(ClienteEntradaDto dto)
    {
        var cliente = new Cliente
        {
            Nome = dto.Nome.Trim(),
            Cpf = dto.Cpf.Trim(),
            Email = dto.Email.Trim()
        };

        await repo.CriarAsync(cliente);
        return new ClienteSaidaDto(cliente.Id, cliente.Nome, cliente.Cpf, cliente.Email);
    }

    public async Task<bool> AtualizarAsync(int id, ClienteEntradaDto dto)
    {
        var cliente = await repo.ObterPorIdAsync(id);
        if (cliente is null) return false;

        cliente.Nome = dto.Nome.Trim();
        cliente.Cpf = dto.Cpf.Trim();
        cliente.Email = dto.Email.Trim();

        await repo.AtualizarAsync(cliente);
        return true;
    }

    public async Task<(bool Sucesso, string? Erro)> ExcluirAsync(int id)
    {
        var cliente = await repo.ObterPorIdAsync(id);
        if (cliente is null) return (false, "NOT_FOUND");

        // Regra: não excluir cliente com vendas vinculadas
        if (await repo.TemVendasAsync(id))
            return (false, "Não é possível excluir cliente com vendas vinculadas.");

        await repo.ExcluirAsync(cliente);
        return (true, null);
    }
}