using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Formularios2
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

    public byte? CantidadGremios { get; set; }

    public byte? CantidadContratistas { get; set; }

    public byte? CantidadResponsables { get; set; }

    public byte? Decreto { get; set; }
}
