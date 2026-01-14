namespace OracleRun.Models;

public class ContribuyenteDto
{
    public string Ruc {get; set;} = string.Empty;
    public string Nombre {get; set;} = string.Empty;
    public decimal SaldoMora {get; set;}
    public DateTime FechaUltimoPago {get; set;}
}