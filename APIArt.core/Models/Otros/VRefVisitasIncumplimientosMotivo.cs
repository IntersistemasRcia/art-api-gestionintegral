using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VRefVisitasIncumplimientosMotivo
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? Categoria { get; set; }

    public string? Descripcion { get; set; }

    public string? Normativas { get; set; }

    public string? CategoriaDescripcion { get; set; }
}
