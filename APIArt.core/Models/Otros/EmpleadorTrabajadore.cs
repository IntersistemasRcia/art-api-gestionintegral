using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class EmpleadorTrabajadore
{
    public int Interno { get; set; }

    public double Cuit { get; set; }

    public double Cuil { get; set; }

    public int Periodo { get; set; }

    public string OrigenTipo { get; set; } = null!;

    public int? OrigenInterno { get; set; }

    public DateTime? AltaFechaHora { get; set; }
}
