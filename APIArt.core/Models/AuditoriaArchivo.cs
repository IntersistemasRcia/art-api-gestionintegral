using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AuditoriaArchivo
{
    public int Interno { get; set; }

    public string? ArchivoNombre { get; set; }

    public int? CampoPrimario { get; set; }

    public byte? Accion { get; set; }

    public string? ErrorCodigo { get; set; }

    public string? ErrorMensaje { get; set; }

    public DateTime? EventoFechaHora { get; set; }

    public string? EquipoNombre { get; set; }

    public string? ExeNombre { get; set; }

    public string? ExeVersion { get; set; }

    public string? ProcesoNombre { get; set; }

    public int? UsuarioInterno { get; set; }

    public double? UsuarioDocumento { get; set; }

    public string? UsuarioNombre { get; set; }
}
