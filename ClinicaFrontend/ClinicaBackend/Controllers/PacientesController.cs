using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Data;

namespace ClinicaBackend.Controllers;

[ApiController]
[Route("api/pacientes")]
public class PacientesController : ControllerBase
{
    private readonly ClinicaContext _db;
    public PacientesController(ClinicaContext db) => _db = db;

    [HttpGet("activos")]
    public async Task<IActionResult> GetActivos()
    {
        var pacientes = await _db.Pacientes
            .Where(p => p.Activo)
            .Select(p => new { p.Id, p.Nombre, p.Apellido })
            .ToListAsync();
        return Ok(pacientes);
    }
}