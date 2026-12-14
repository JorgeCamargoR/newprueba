using System.Reflection;
using MySqlConnector;
using WebApiTest.Data;
using WebApiTest.Middleware;
using WebApiTest.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- Servicios ----------

builder.Services.AddControllers();

// Swagger, con los comentarios XML de los controladores y DTOs.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    var archivoXml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    opciones.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, archivoXml));
});

// Manejo global de errores en formato ProblemDetails.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorErroresGlobal>();

// CORS: solo el frontend Angular puede llamar a la API.
const string PoliticaAngular = "_permitirAngular";
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy(PoliticaAngular, politica =>
        politica.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod());
});

// Fuente de conexiones MySQL (singleton, con pool). La cadena viene de user-secrets.
var cadenaConexion = builder.Configuration.GetConnectionString("default")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'default'.");
builder.Services.AddSingleton(new MySqlDataSource(cadenaConexion));

// Capa de acceso a datos
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<ICatalogoRepository, CatalogoRepository>();

// Capa de negocio
builder.Services.AddScoped<IPacienteService, PacienteService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();

var app = builder.Build();

// ---------- Pipeline HTTP ----------

app.UseExceptionHandler();   // primero, para capturar errores de todo lo que sigue

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(PoliticaAngular);
app.UseAuthorization();
app.MapControllers();

app.Run();

// Permite que el proyecto de pruebas use WebApplicationFactory<Program>.
public partial class Program { }