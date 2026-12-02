using Microsoft.AspNetCore.Mvc;
using VendaVeiculos.Api.DTOs;
using VendaVeiculos.Api.Services.Interfaces;

namespace VendaVeiculos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
// Recebe requisições HTTP de Clientes e delega ao IClienteService
public class ClientesController(IClienteService service) : ControllerBase // Controller está dependendo da interface IClienteService, que define os métodos que o controller pode chamar.
{
    [HttpGet]
    public async Task<ActionResult<List<ClienteSaidaDto>>> ObterTodosAsync()
        => Ok(await service.ObterTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteSaidaDto>> ObterPorIdAsync(int id)
    {
        var cliente = await service.ObterPorIdAsync(id);
        return cliente is null ? NotFound() : Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteSaidaDto>> CriarAsync(ClienteEntradaDto dto)
    {
        var criado = await service.CriarAsync(dto);
        return CreatedAtAction("ObterPorId", new { id = criado.Id }, criado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarAsync(int id, ClienteEntradaDto dto)
        => await service.AtualizarAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirAsync(int id)
    {
        var (sucesso, erro) = await service.ExcluirAsync(id);
        if (sucesso) return NoContent();
        return erro == "NOT_FOUND" ? NotFound() : BadRequest(new { mensagem = erro });
    }
}