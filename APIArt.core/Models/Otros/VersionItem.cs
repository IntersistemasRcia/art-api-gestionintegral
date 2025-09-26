using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VersionItem
{
    public int Interno { get; set; }

    public int? InternoElemento { get; set; }

    public int? FechaDesarrollo { get; set; }

    public int? FechaVerificacion { get; set; }

    public string? Caracteristica { get; set; }

    public string? Comentario { get; set; }
}
