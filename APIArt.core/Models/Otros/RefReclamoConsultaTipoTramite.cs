using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefReclamoConsultaTipoTramite
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

    public int? BajaFecha { get; set; }
}
