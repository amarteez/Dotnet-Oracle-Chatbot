using Oracle.ManagedDataAccess.Client;
using OracleRun.Infrastructure;
using OracleRun.Models;

namespace OracleRun.Data;

public class OracleRepository
{
    private readonly OracleConnectionFactory _factory;

    public OracleRepository(OracleConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<ContribuyenteDto?> GetContribuyenteByRucAsync(string ruc)
    {
        using var connection = _factory.Create();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT RUC, NOMBRE, SALDO_MORA, FECHA_ULTIMO_PAGO
            FROM CONTRIBUYENTES
            WHERE RUC = :ruc
        """;

        command.Parameters.Add(new OracleParameter("ruc", ruc));

        using var reader = await command.ExecuteReaderAsync();
        if (!reader.Read())
            return null;

        return new ContribuyenteDto
        {
            Ruc = reader.GetString(0),
            Nombre = reader.GetString(1),
            SaldoMora = reader.GetDecimal(2),
            FechaUltimoPago = reader.GetDateTime(3)
        };
    }
}
