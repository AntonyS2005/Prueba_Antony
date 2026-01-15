namespace Prueba_Antony.Models
{
    public class Marca
    {
        public int IdMarca { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int Activo { get; set; }

        public string? UsuarioIng { get; set; }
        public DateTime FechaIng { get; set; }
        public string? UsuarioAct { get; set; }
        public DateTime? FechaAct { get; set; }
    }
}
