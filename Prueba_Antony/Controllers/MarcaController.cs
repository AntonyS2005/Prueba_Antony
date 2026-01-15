using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Prueba_Antony.Interfaces;
using Prueba_Antony.Models;

namespace Prueba_Antony.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MarcaController(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        [HttpGet("Buscar")]
        public async Task<IActionResult> Buscar()
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();
                // SQL directo
                string query = "SELECT * FROM MARCA WHERE ACTIVO = 1 ORDER BY IDMARCA ASC";

                var lista = await db.QueryAsync<Marca>(query);

                response.Datos = lista;
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = "Error: " + ex.Message;
                return StatusCode(500, response);
            }

            return Ok(response);
        }


        [HttpGet("BuscarId/{id}")]
        public async Task<IActionResult> BuscarId(int id)
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();
                string query = "SELECT * FROM MARCA WHERE IDMARCA = :id AND ACTIVO = 1";

                var marca = await db.QueryFirstOrDefaultAsync<Marca>(query, new { id });

                if (marca == null)
                {
                    response.Status = 404;
                    response.Error = "Marca no encontrada.";
                    return NotFound(response);
                }

                response.Datos = marca;
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = ex.Message;
                return StatusCode(500, response);
            }

            return Ok(response);
        }

        [HttpGet("Buscar/General")]
        public async Task<IActionResult> BuscarGeneralId(int id)
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();
                string query = "SELECT * FROM MARCA WHERE ORDER BY IDMARCA ASC";

                var marca = await db.QueryFirstOrDefaultAsync<Marca>(query, new { id });

                if (marca == null)
                {
                    response.Status = 404;
                    response.Error = "Marca no encontrada.";
                    return NotFound(response);
                }

                response.Datos = marca;
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = ex.Message;
                return StatusCode(500, response);
            }

            return Ok(response);
        }

        [HttpPost("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] Marca marca)
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();

                var parametros = new DynamicParameters();
                parametros.Add("p_opcion", "C");
                parametros.Add("p_idmarca", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parametros.Add("p_nombre", marca.Nombre);
                parametros.Add("p_descripcion", marca.Descripcion);
                parametros.Add("p_activo", 1);
                parametros.Add("p_usuario", marca.UsuarioIng);

                await db.ExecuteAsync("sp_crud_marca", parametros, commandType: CommandType.StoredProcedure);


                marca.IdMarca = parametros.Get<int>("p_idmarca");

                response.Datos = marca;
                response.Status = 201;
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = "Error al guardar: " + ex.Message;
                return StatusCode(500, response);
            }

            return StatusCode(201, response);
        }


        [HttpPut("Modificar")]
        public async Task<IActionResult> Modificar([FromBody] Marca marca)
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();

                var parametros = new DynamicParameters();
                parametros.Add("p_opcion", "U");
                parametros.Add("p_idmarca", marca.IdMarca, direction: ParameterDirection.InputOutput);
                parametros.Add("p_nombre", marca.Nombre);
                parametros.Add("p_descripcion", marca.Descripcion);
                parametros.Add("p_activo", marca.Activo);
                parametros.Add("p_usuario", marca.UsuarioAct);

                await db.ExecuteAsync("sp_crud_marca", parametros, commandType: CommandType.StoredProcedure);

                response.Datos = "Marca actualizada correctamente.";
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = "Error al actualizar: " + ex.Message;
                return StatusCode(500, response);
            }

            return Ok(response);
        }
    }
}