namespace OracleRun.Services;

public static class DbSchemaContext
{
    public const string ContribuyentesSchema = """
    Tabla: CONTRIBUYENTES
    Columnas:
    - RUC (VARCHAR2)
    - NOMBRE (VARCHAR2)
    - SALDO_MOROSO (NUMBER)
    - FECHA_ULTIMO_PAGO (DATE)
    """;
}
