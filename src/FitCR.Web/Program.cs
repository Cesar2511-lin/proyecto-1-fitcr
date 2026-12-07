using FitCR.Controllers;
using FitCR.Data;
using FitCR.Services;
using FitCR.Web.Components;
using FitCR.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Persistencia relacional SQLite compartida y controladores de dominio
builder.Services.AddSingleton<IFitRepository>(_ => FitDataService.Instancia);
builder.Services.AddSingleton(_ => new ServicioHoraPublica(builder.Configuration["ApiHoraPublica"]));
builder.Services.AddSingleton<IPasarelaPagos>(_ => new PasarelaPagosLista(
    builder.Configuration["PasarelaPagos:NombreProveedor"],
    builder.Configuration.GetValue("PasarelaPagos:ModoPreparado", true)));
builder.Services.AddScoped<UsuarioController>();
builder.Services.AddScoped<RutinaController>();
builder.Services.AddScoped<ClaseController>();
builder.Services.AddScoped<GamificacionController>();
builder.Services.AddScoped<DashboardController>();
builder.Services.AddScoped<PagoController>();
builder.Services.AddScoped<SesionFitService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
