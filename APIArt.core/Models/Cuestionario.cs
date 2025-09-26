using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Cuestionario
{
    public int Interno { get; set; }

    public int? InternoSeccion { get; set; }

    public int? Orden { get; set; }

    public int? Codigo { get; set; }

    public string? Pregunta { get; set; }

    public string? Comentario { get; set; }

    public int? BajaFecha { get; set; }

    public bool? BreakPdf { get; set; }
}
