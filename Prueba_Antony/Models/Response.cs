namespace Prueba_Antony.Models
{
    public class Response
    {
        public int Status { get; set; }
        public string? Error { get; set; }
        public object? Datos { get; set; }

        public Response()
        {
            Status = 200;
            Error = "";
            Datos = null;
        }
    }
}
