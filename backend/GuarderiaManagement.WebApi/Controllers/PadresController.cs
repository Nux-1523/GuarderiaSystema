using GuarderiaManagement.Application.Padres;
using GuarderiaManagement.Application.Padres.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GuarderiaManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PadresController : ControllerBase
{
    private readonly IPadreService _service;
    public PadresController(IPadreService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<PadreDto>>> Get() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<PadreDto>> GetById(int id) =>
        Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<PadreDto>> Post(PadreUpsertDto dto)
    {
        var creado = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.PadreId }, creado);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PadreDto>> Put(int id, PadreUpsertDto dto) =>
        Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
