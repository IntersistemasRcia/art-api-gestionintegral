using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VersionElemento
{
    public int Interno { get; set; }

    public int? VersionInterno { get; set; }

    public int? FechaDesarrollo { get; set; }

    public int? FechaVerificacion { get; set; }

    public string? Caracteristica { get; set; }

    public string? Comentario { get; set; }
}
