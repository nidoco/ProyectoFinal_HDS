namespace ClinicaBackend.Models;

public class Evolucion
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
    public DateTime Fecha { get; set; }
    public string Diagnostico { get; set; } = "";
    public string Tratamiento { get; set; } = "";
    public string NotasAdicionales { get; set; } = "";
}