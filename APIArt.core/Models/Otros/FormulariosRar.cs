using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class FormulariosRar
{
    public int Interno { get; set; }

    public int InternoEstablecimiento { get; set; }

    public int CantTrabajadoresExpuestos { get; set; }

    public int CantTrabajadoresNoExpuestos { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int? InternoPresentacion { get; set; }
}
