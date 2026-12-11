using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WebApiTest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacienteController : ControllerBase
{
    private readonly string _cadena;

    public PacienteController(IConfiguration config)
    {
        _cadena = config.GetConnectionString("default") ?? throw new InvalidOperationException("Error");
    }

    [HttpGet]
   public async Task<ActionResult<IEnumerable<Paciente>>> Get()
    {
        var pacientes = new List<Paciente>();

        const string sql = @"SELECT *
                             FROM paciente";

        try
        {
            await using var conexion = new MySqlConnection(_cadena);
            await conexion.OpenAsync();

            await using var comando = new MySqlCommand(sql, conexion);
            await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            pacientes.Add(new Paciente
            {
                id                 = Convert.ToInt32(lector["id"]),
                documento     = Convert.ToString(lector["documento"]) ?? "",
                nombre   = Convert.ToString(lector["nombre"]) ?? "",
            });
        }
            return Ok(pacientes);
        }
        catch (MySqlException ex)
        {
            return StatusCode(500, $"Error consultando la base de datos: {ex.Message}");
        }
    }
}

    
