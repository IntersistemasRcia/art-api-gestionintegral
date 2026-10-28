using System;
using System.Collections.Generic;

namespace core.Models;

public partial class AfipDeterminativa
{
    public int Interno { get; set; }

    public int? IdArchivo { get; set; }

    public double? Cuit { get; set; }

    public int? Periodo { get; set; }

    public double? IdObligacion { get; set; }

    public short? SecuenciaObligacion { get; set; }

    public short? Banco { get; set; }

    public int? FechaPresentacion { get; set; }

    public string? CodRectificativa { get; set; }

    public double? Alicuota { get; set; }

    public double? CuotaFija { get; set; }

    public double? PagoTotal { get; set; }

    public int? Art { get; set; }

    public byte? EmpPersTemp { get; set; }

    public short? Version { get; set; }

    public int? CantEmpl { get; set; }

    public double? TotRemImpo { get; set; }

    public short? ReleaseVersion { get; set; }

    public int? CantR3 { get; set; }

    public decimal CuotaFijaVigente { get; set; } = 0;

    public int AFIPArchivoDeterminativasInterno { get; set; } = 0;
}
