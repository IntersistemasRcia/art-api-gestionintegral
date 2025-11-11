using System;
using System.Collections.Generic;

namespace APIArt.core.Models.Denuncias;

public partial class DenunciaSiniestroPractica
{
    public int Interno { get; set; }

    public int InternoSiniestro { get; set; }

    public int? CodigoInos { get; set; }

    public float? Cantidad { get; set; }

    public string? Descripcion { get; set; }

    public float? Valor { get; set; }

    public int? VencimientoFecha { get; set; }

    public int? RealizacionFecha { get; set; }

    public int? AutorizacionFecha { get; set; }

    public string? AutorizacionComentario { get; set; }

    public double? PrestadorCuit { get; set; }
}
