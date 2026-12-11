using MySqlConnector;
using WebApiTest.Data;
using WebApiTest.Services;;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var MyAllowSpecificOrigins = "_permitirAngular";
builder.Services.AddCors(options =>
{
   options.AddPolicy(name: MyAllowSpecificOrigins, policy =>
        policy.WithOrigins("http://localhost:4200")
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();
