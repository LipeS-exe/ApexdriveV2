using Microsoft.AspNetCore.Mvc;
using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// Recebe requisições HTTP de Vendas e delega ao IVendaService
public class VendasController(IVendaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VendaSaidaDto>>> ObterTodasAsync()
        => Ok(await service.ObterTodasAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VendaSaidaDto>> ObterPorIdAsync(int id)
    {
        var venda = await service.ObterPorIdAsync(id);
        return venda is null ? NotFound() : Ok(venda);
    }

    [HttpPost]
    public async Task<ActionResult<VendaSaidaDto>> RegistrarAsync(VendaEntradaDto dto)
    {
        var (dados, erro) = await service.RegistrarAsync(dto);
        if (erro is not null) return BadRequest(new { mensagem = erro });
        return CreatedAtAction("ObterPorId", new { id = dados!.Id }, dados);
    }
}