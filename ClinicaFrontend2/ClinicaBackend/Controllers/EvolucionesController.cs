using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Data;
using ClinicaBackend.Models;

namespace ClinicaBackend.Controllers;

[ApiController]
[Route("api")]
public class EvolucionesController : ControllerBase
{
    private readonly ClinicaContext _db;
    public EvolucionesController(ClinicaContext db) => _db = db;

    [HttpGet("historial/paciente/{pacienteId}")]
    public async Task<IActionResult> GetHistorial(int pacienteId)
    {
        var evoluciones = await _db.Evoluciones
            .Where(e => e.PacienteId == pacienteId)
            .OrderByDescending(e => e.Fecha)
            .ToListAsync();
        return Ok(evoluciones);
    }

    [HttpPost("evoluciones")]
    public async Task<IActionResult> Create([FromBody] Evolucion evolucion)
    {
        if (evolucion.Fecha > DateTime.Today)
            return BadRequest("La fecha no puede ser futura.");

        _db.Evoluciones.Add(evolucion);
        await _db.SaveChangesAsync();
        return Ok(evolucion);
    }

    [HttpGet("evoluciones/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ev = await _db.Evoluciones.FindAsync(id);
        if (ev == null) return NotFound();
        return Ok(ev);
    }
}