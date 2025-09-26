using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VwAtencionAlPublico
{
    public int Interno { get; set; }

    public DateTime? Apertura { get; set; }

    public DateTime? Cierre { get; set; }

    public string? TemaDescripcion { get; set; }

    public string? CategoriaDescripcion { get; set; }

    public string? TipoTramiteDescripcion { get; set; }

    public string? ContactoNombre { get; set; }

    public double? ContactoDocNro { get; set; }

    public string? MedioDireccion { get; set; }

    public string? AfiliadoComentario { get; set; }
}
