using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class GestionMovimientoImagen
{
    public int Interno { get; set; }

    public int? InternoMovGestion { get; set; }

    public string? ArchivoNombre { get; set; }

    public string? Referencia { get; set; }

    public byte[]? Imagen { get; set; }
}
