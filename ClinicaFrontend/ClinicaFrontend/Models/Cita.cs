using System.ComponentModel.DataAnnotations;

namespace ClinicaFrontend.Models;

public class Cita
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Selecciona un paciente")]
    public int PacienteId { get; set; }

    public string PacienteNombre { get; set; } = "";

    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime FechaHora { get; set; } = DateTime.Now.AddDays(1);

    [Required(ErrorMessage = "El motivo es obligatorio")]
    [MinLength(5, ErrorMessage = "El motivo debe tener al menos 5 caracteres")]
    public string Motivo { get; set; } = "";

    [Required(ErrorMessage = "El médico es obligatorio")]
    public string Medico { get; set; } = "";

    public string Estado { get; set; } = "programada";
}