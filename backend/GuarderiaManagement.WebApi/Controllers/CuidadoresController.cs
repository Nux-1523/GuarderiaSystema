using GuarderiaManagement.Application.Cuidadores;
using GuarderiaManagement.Application.Cuidadores.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GuarderiaManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuidadoresController : ControllerBase
{
    private readonly ICuidadorService _service;
    public CuidadoresController(ICuidadorService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<CuidadorDto>>> Get() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<CuidadorDto>> GetById(int id) =>
        Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<CuidadorDto>> Post(CuidadorUpsertDto dto)
    {
        var creado = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.CuidadorId }, creado);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CuidadorDto>> Put(int id, CuidadorUpsertDto dto) =>
        Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
