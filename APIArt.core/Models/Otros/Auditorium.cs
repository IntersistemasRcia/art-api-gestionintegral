using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Auditorium
{
    public int Interno { get; set; }

    public int? AutDocumentoInterno { get; set; }

    public string? Equipo { get; set; }

    public string? Archivo { get; set; }

    public byte? Accion { get; set; }

    public string? Proceso { get; set; }

    public int? ErrorCodigo { get; set; }

    public string? ErrorMensaje { get; set; }

    public DateTime? FechaHora { get; set; }
}
