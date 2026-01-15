using Oracle.ManagedDataAccess.Client;
using Prueba_Antony.Interfaces;
using System.Data;

namespace Prueba_Antony.Infrastructure
{
    public class OracleConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public OracleConnectionFactory(IConfiguration configuration)
        {
            
            _connectionString = configuration.GetConnectionString("OracleConnection")
                                ?? throw new ArgumentNullException("La cadena de conexión 'OracleConnection' no está configurada.");
        }

        public IDbConnection CreateConnection()
        {
            return new OracleConnection(_connectionString);
        }
    }
}
