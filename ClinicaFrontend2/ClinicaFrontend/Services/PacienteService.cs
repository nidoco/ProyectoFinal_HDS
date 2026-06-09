using System.Net.Http.Json;
using ClinicaFrontend.Models;

namespace ClinicaFrontend.Services;

public class PacientesService
{
    private readonly HttpClient _http;

    public PacientesService(HttpClient http) => _http = http;

    public async Task<List<Paciente>> ObtenerActivos()
    {
        return await _http.GetFromJsonAsync<List<Paciente>>("api/pacientes/activos")
               ?? new List<Paciente>();
    }
}