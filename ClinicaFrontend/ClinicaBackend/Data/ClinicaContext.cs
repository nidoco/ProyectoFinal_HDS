using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Models;

namespace ClinicaBackend.Data;

public class ClinicaContext : DbContext
{
    public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options) { }

    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<Evolucion> Evoluciones { get; set; }
}