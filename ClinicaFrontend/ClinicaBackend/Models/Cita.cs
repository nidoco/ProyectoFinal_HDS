namespace ClinicaBackend.Models;

public class Cita
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; } = "";
    public string Medico { get; set; } = "";
    public string Estado { get; set; } = "programada";
}