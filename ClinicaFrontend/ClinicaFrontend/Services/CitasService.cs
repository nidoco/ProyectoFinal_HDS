using System.Net;
using System.Net.Http.Json;
using ClinicaFrontend.Models;

namespace ClinicaFrontend.Services;

public class CitasService
{
    private readonly HttpClient _http;

    public CitasService(HttpClient http) => _http = http;

    public async Task<List<Cita>> ObtenerTodas()
        => await _http.GetFromJsonAsync<List<Cita>>("api/citas") ?? new();

    public async Task<Cita?> ObtenerPorId(int id)
        => await _http.GetFromJsonAsync<Cita>($"api/citas/{id}");

    public async Task<(bool ok, string error)> Crear(Cita cita)
    {
        var resp = await _http.PostAsJsonAsync("api/citas", cita);
        if (resp.IsSuccessStatusCode) return (true, "");
        if (resp.StatusCode == HttpStatusCode.Conflict)
            return (false, "Ya existe una cita para este paciente en esa fecha y hora.");
        return (false, "No se pudo guardar la cita. Intenta de nuevo.");
    }

    public async Task<(bool ok, string error)> Actualizar(int id, Cita cita)
    {
        var resp = await _http.PutAsJsonAsync($"api/citas/{id}", cita);
        if (resp.IsSuccessStatusCode) return (true, "");
        if (resp.StatusCode == HttpStatusCode.Conflict)
            return (false, "Cita duplicada: mismo paciente, fecha y hora.");
        return (false, "No se pudo actualizar la cita.");
    }

    public async Task<(bool ok, string error)> Cancelar(int id)
    {
        var resp = await _http.DeleteAsync($"api/citas/{id}");
        return resp.IsSuccessStatusCode
            ? (true, "")
            : (false, "No se pudo cancelar la cita.");
    }
}