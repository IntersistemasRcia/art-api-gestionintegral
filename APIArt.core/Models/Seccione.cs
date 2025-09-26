using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Seccione
{
    public int Interno { get; set; }

    public int? InternoFormulario { get; set; }

    public int? Orden { get; set; }

    public string? Descripcion { get; set; }

    public byte? TieneNoAplica { get; set; }

    public string? Comentario { get; set; }

    public int? Pagina { get; set; }

    public byte? Baja { get; set; }

    public string? Planilla { get; set; }

    public bool? BreakPdf { get; set; }
}
