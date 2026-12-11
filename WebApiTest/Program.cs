//using MySql.Data.MySqlClient;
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

/*
var connectionString = builder.Configuration.GetConnectionString("default");

try{
using  var conexion = new  MySqlConnection(connectionString);

    conexion.Open();
    Console.WriteLine("Conectado a Mysql");
    // Do work here.
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}
*/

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
