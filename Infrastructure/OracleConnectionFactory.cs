using Oracle.ManagedDataAccess.Client;

namespace OracleRun.Infrastructure;

public class OracleConnectionFactory
{
    private readonly IConfiguration _configuration;

    public OracleConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public OracleConnection Create()
    {
        var connectionString = _configuration.GetConnectionString("OracleDb");
        return new OracleConnection(connectionString);
    }
}
