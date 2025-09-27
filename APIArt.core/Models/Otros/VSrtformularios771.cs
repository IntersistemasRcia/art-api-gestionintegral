using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSrtformularios771
{
    public string Tipo { get; set; } = null!;

    public int Interno { get; set; }

    public byte? Formulario { get; set; }

    public short? Anio { get; set; }

    public byte? Periodo { get; set; }

    public string? Observacion { get; set; }

    public DateTime? Alta { get; set; }

    public DateTime? Modificacion { get; set; }
}
