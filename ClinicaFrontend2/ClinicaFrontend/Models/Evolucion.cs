using System.ComponentModel.DataAnnotations;

namespace ClinicaFrontend.Models;

public class Evolucion
{
    public int Id { get; set; }

    public int PacienteId { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "El diagnóstico es obligatorio")]
    public string Diagnostico { get; set; } = "";

    [Required(ErrorMessage = "El tratamiento es obligatorio")]
    public string Tratamiento { get; set; } = "";

    public string NotasAdicionales { get; set; } = "";
}