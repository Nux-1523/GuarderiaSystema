using GuarderiaManagement.Application.Ninos;
using GuarderiaManagement.Application.Ninos.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GuarderiaManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NinosController : ControllerBase
{
    private readonly INinoService _service;
    public NinosController(INinoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<NinoDto>>> Get() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<NinoDto>> GetById(int id) =>
        Ok(await _service.GetByIdAsync(id));

    // Niños de un padre específico (demuestra la relación Padre -> Niños)
    [HttpGet("por-padre/{padreId}")]
    public async Task<ActionResult<List<NinoDto>>> GetByPadre(int padreId) =>
        Ok(await _service.GetByPadreIdAsync(padreId));

    // Niños de un grupo específico (se relaciona conceptualmente con Actividades por Grupo)
    [HttpGet("por-grupo/{grupo}")]
    public async Task<ActionResult<List<NinoDto>>> GetByGrupo(string grupo) =>
        Ok(await _service.GetByGrupoAsync(grupo));

    [HttpPost]
    public async Task<ActionResult<NinoDto>> Post(NinoUpsertDto dto)
    {
        var creado = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.NinoId }, creado);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<NinoDto>> Put(int id, NinoUpsertDto dto) =>
        Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
