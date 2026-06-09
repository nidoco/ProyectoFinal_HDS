using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Data;
using ClinicaBackend.Models;

namespace ClinicaBackend.Controllers;

[ApiController]
[Route("api/citas")]
public class CitasController : ControllerBase
{
    private readonly ClinicaContext _db;
    public CitasController(ClinicaContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var citas = await _db.Citas
            .Include(c => c.Paciente)
            .Select(c => new {
                c.Id,
                c.PacienteId,
                PacienteNombre = c.Paciente!.Nombre + " " + c.Paciente.Apellido,
                c.FechaHora,
                c.Motivo,
                c.Medico,
                c.Estado
            })
            .ToListAsync();
        return Ok(citas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cita = await _db.Citas.Include(c => c.Paciente).FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null) return NotFound();
        return Ok(cita);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Cita cita)
    {
        bool duplicado = await _db.Citas.AnyAsync(c =>
            c.PacienteId == cita.PacienteId &&
            c.FechaHora == cita.FechaHora &&
            c.Estado != "cancelada");

        if (duplicado) return Conflict("Ya existe una cita para ese paciente en esa fecha y hora.");

        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();
        return Ok(cita);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Cita cita)
    {
        var existente = await _db.Citas.FindAsync(id);
        if (existente == null) return NotFound();

        bool duplicado = await _db.Citas.AnyAsync(c =>
            c.Id != id &&
            c.PacienteId == cita.PacienteId &&
            c.FechaHora == cita.FechaHora &&
            c.Estado != "cancelada");

        if (duplicado) return Conflict("Cita duplicada.");

        existente.PacienteId = cita.PacienteId;
        existente.FechaHora = cita.FechaHora;
        existente.Motivo = cita.Motivo;
        existente.Medico = cita.Medico;
        existente.Estado = cita.Estado;

        await _db.SaveChangesAsync();
        return Ok(existente);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var cita = await _db.Citas.FindAsync(id);
        if (cita == null) return NotFound();

        cita.Estado = "cancelada";
        await _db.SaveChangesAsync();
        return Ok();
    }
}