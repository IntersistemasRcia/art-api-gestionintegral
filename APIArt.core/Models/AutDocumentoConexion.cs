using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AutDocumentoConexion
{
    public int Interno { get; set; }

    public int? AutDocumentoInterno { get; set; }

    public double? AutDocumentoDocumento { get; set; }

    public string? AutDocumentoNombre { get; set; }

    public string? ConexionTipo { get; set; }

    public string? DesconexionTipo { get; set; }

    public DateTime? ConexionFechaHora { get; set; }

    public DateTime? DesconexionFechaHora { get; set; }
}
