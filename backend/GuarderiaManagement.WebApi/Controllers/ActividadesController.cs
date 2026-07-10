using GuarderiaManagement.Application.Actividades;
using GuarderiaManagement.Application.Actividades.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GuarderiaManagement.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActividadesController : ControllerBase
{
    private readonly IActividadService _service;
    public ActividadesController(IActividadService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<ActividadDto>>> Get() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<ActividadDto>> GetById(int id) =>
        Ok(await _service.GetByIdAsync(id));

    // Actividades de un grupo (se relaciona con los Niños de ese mismo grupo)
    [HttpGet("por-grupo/{grupo}")]
    public async Task<ActionResult<List<ActividadDto>>> GetByGrupo(string grupo) =>
        Ok(await _service.GetByGrupoAsync(grupo));

    [HttpPost]
    public async Task<ActionResult<ActividadDto>> Post(ActividadUpsertDto dto)
    {
        var creada = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = creada.ActividadId }, creada);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ActividadDto>> Put(int id, ActividadUpsertDto dto) =>
        Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
