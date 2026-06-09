using System.Net.Http.Json;
using ClinicaFrontend.Models;

namespace ClinicaFrontend.Services;

public class EvolucionesService
{
    private readonly HttpClient _http;

    public EvolucionesService(HttpClient http) => _http = http;

    public async Task<List<Evolucion>> ObtenerPorPaciente(int pacienteId)
    {
        var lista = await _http.GetFromJsonAsync<List<Evolucion>>($"api/historial/paciente/{pacienteId}")
                    ?? new();
        return lista.OrderByDescending(e => e.Fecha).ToList();
    }

    public async Task<(bool ok, string error)> Agregar(Evolucion evolucion)
    {
        if (evolucion.Fecha > DateTime.Today)
            return (false, "La fecha de evolución no puede ser futura.");

        var resp = await _http.PostAsJsonAsync("api/evoluciones", evolucion);
        return resp.IsSuccessStatusCode
            ? (true, "")
            : (false, "No se pudo guardar la evolución.");
    }
}