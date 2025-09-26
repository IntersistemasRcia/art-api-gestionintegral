using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ReclamoConsultaContacto
{
    public int Interno { get; set; }

    public short? DocTipo { get; set; }

    public double? DocNro { get; set; }

    public byte? TrabajadorEmpleador { get; set; }

    public string? Nombre { get; set; }
}
