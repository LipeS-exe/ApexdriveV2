using Microsoft.AspNetCore.Mvc;
using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// Recebe requisições HTTP de Veículos e delega ao IVeiculoService
public class VeiculosController(IVeiculoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VeiculoSaidaDto>>> ObterTodosAsync()
        => Ok(await service.ObterTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeiculoSaidaDto>> ObterPorIdAsync(int id)
    {
        var veiculo = await service.ObterPorIdAsync(id);
        return veiculo is null ? NotFound() : Ok(veiculo);
    }

    [HttpPost]
    public async Task<ActionResult<VeiculoSaidaDto>> CriarAsync(VeiculoEntradaDto dto)
    {
        var (dados, erro) = await service.CriarAsync(dto);
        if (erro is not null) return BadRequest(new { mensagem = erro });
        return CreatedAtAction("ObterPorId", new { id = dados!.Id }, dados);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarAsync(int id, VeiculoEntradaDto dto)
    {
        var (sucesso, erro) = await service.AtualizarAsync(id, dto);
        if (sucesso) return NoContent();
        return erro == "NOT_FOUND" ? NotFound() : BadRequest(new { mensagem = erro });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirAsync(int id)
    {
        var (sucesso, erro) = await service.ExcluirAsync(id);
        if (sucesso) return NoContent();
        return erro == "NOT_FOUND" ? NotFound() : BadRequest(new { mensagem = erro });
    }
}