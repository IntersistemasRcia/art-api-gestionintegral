using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class AutDocumento
{
    public int Interno { get; set; }

    public double Documento { get; set; }

    public string Nombre { get; set; } = null!;

    public double Clave { get; set; }

    public int? FechaVigenciaDesde { get; set; }

    public int? FechaVigenciaHasta { get; set; }

    public string? Comentario { get; set; }

    public string? Email { get; set; }
}
