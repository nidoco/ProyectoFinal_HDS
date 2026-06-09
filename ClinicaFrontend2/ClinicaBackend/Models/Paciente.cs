namespace ClinicaBackend.Models;

public class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public bool Activo { get; set; } = true;
}