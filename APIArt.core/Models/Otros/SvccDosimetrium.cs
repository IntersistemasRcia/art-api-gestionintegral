using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccDosimetrium
{
    public int Interno { get; set; }

    public int? EquipoRadiologicoInterno { get; set; }

    public int? IdDosimetria { get; set; }

    public int? CantidadDePersonal { get; set; }

    public int? IdTipoDosimetria { get; set; }

    public int? IdMetodoDosimetria { get; set; }

    public double? CuitResponsable { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
