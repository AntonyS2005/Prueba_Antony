using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Prueba_Antony.Interfaces;
using Prueba_Antony.Models;

namespace Prueba_Antony.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ProductoController(IDbConnectionFactory connectionFactory)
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

                string query = "SELECT * FROM PRODUCTO WHERE ACTIVO = 1 ORDER BY IDPRODUCTO ASC";

                var lista = await db.QueryAsync<Producto>(query);

                response.Datos = lista;
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = "Error interno";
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

                string query = "SELECT * FROM PRODUCTO WHERE IDPRODUCTO = :id AND ACTIVO = 1";

                var producto = await db.QueryFirstOrDefaultAsync<Producto>(query, new { id });

                if (producto == null)
                {
                    response.Status = 404;
                    response.Error = "Producto no encontrado o inactivo.";
                    return NotFound(response);
                }

                response.Datos = producto;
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
        public async Task<IActionResult> Guardar([FromBody] Producto producto)
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();

                var parametros = new DynamicParameters();
                parametros.Add("p_opcion", "C");

                parametros.Add(
    "p_idproducto",
    producto.IdProducto,
    dbType: DbType.Int32,
    direction: ParameterDirection.InputOutput
);


                parametros.Add("p_idmarca", producto.IdMarca);
                parametros.Add("p_nombre", producto.Nombre);
                parametros.Add("p_descripcion", producto.Descripcion);
                parametros.Add("p_costo", producto.Costo);
                parametros.Add("p_stock", producto.Stock);
                parametros.Add("p_activo", 1); 
                parametros.Add("p_usuario", producto.UsuarioIng); 

                await db.ExecuteAsync("sp_crud_producto", parametros, commandType: CommandType.StoredProcedure);

                int nuevoId = parametros.Get<int>("p_idproducto");
                producto.IdProducto = nuevoId;

                response.Datos = producto;
                response.Status = 201; 
            }
            catch (Exception ex)
            {
                response.Status = 500;
                response.Error = "Error al guardar ";
                return StatusCode(500, response);
            }

            return StatusCode(201, response);
        }

       
        [HttpPut("Modificar")]
        public async Task<IActionResult> Modificar([FromBody] Producto producto)
        {
            var response = new Response();
            try
            {
                using var db = _connectionFactory.CreateConnection();

                var parametros = new DynamicParameters();
                parametros.Add("p_opcion", "U"); 

                parametros.Add("p_idproducto", producto.IdProducto, direction: ParameterDirection.InputOutput);

                parametros.Add("p_idmarca", producto.IdMarca);
                parametros.Add("p_nombre", producto.Nombre);
                parametros.Add("p_descripcion", producto.Descripcion);
                parametros.Add("p_costo", producto.Costo);
                parametros.Add("p_stock", producto.Stock);

                parametros.Add("p_activo", producto.Activo);

                parametros.Add("p_usuario", producto.UsuarioAct); 

                await db.ExecuteAsync("sp_crud_producto", parametros, commandType: CommandType.StoredProcedure);

                response.Datos = "Registro actualizado correctamente.";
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