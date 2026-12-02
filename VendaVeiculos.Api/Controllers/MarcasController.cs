using Microsoft.AspNetCore.Mvc;
using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// Recebe requisições HTTP de Marcas e delega ao IMarcaService
public class MarcasController(IMarcaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MarcaSaidaDto>>> ObterTodosAsync()
        => Ok(await service.ObterTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MarcaSaidaDto>> ObterPorIdAsync(int id)
    {
        var marca = await service.ObterPorIdAsync(id);
        return marca is null ? NotFound() : Ok(marca);
    }

    [HttpPost]
    public async Task<ActionResult<MarcaSaidaDto>> CriarAsync(MarcaEntradaDto dto)
    {
        var criada = await service.CriarAsync(dto);
        return CreatedAtAction("ObterPorId", new { id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarAsync(int id, MarcaEntradaDto dto)
        => await service.AtualizarAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirAsync(int id)
    {
        var (sucesso, erro) = await service.ExcluirAsync(id);
        if (sucesso) return NoContent();
        return erro == "NOT_FOUND" ? NotFound() : BadRequest(new { mensagem = erro });
    }
}