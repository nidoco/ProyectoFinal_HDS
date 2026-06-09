using ClinicaFrontend.Components;
using ClinicaFrontend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("https://localhost:7178") }); //7179 PARA SOLITO Y 7178 PARA LOS ENDPOINTS DEL OTRO PROYECTO

builder.Services.AddScoped<CitasService>();
builder.Services.AddScoped<PacientesService>();
builder.Services.AddScoped<EvolucionesService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();