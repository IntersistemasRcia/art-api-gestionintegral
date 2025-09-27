using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSrtlotePese
{
    public int Interno { get; set; }

    public int? PesecaratulaInterno { get; set; }

    public int? InternoReferencia { get; set; }

    public string? RegistroTipo { get; set; }

    public DateTime? ModificacionFechaHora { get; set; }

    public DateTime? EnvioFechaHora { get; set; }

    public byte? EnvioSecuencia { get; set; }

    public string? Estado { get; set; }

    public string? Registro { get; set; }

    public string? ArchivoNombre { get; set; }

    public string? ArchivoDescripcion { get; set; }

    public string? Estado1 { get; set; }

    public int? PesecarCasoNumero { get; set; }

    public int? PesecarMuestraNumero { get; set; }

    public long? PesecarEmpleadorCuit { get; set; }

    public string? PesecarEmpleadorRazonSocial { get; set; }
}
