using System;
using System.Collections.Generic;

namespace APIArt.core.Models.Denuncias;

public partial class DenunciaInstanciaReintegroDetalle
{
    public int Interno { get; set; }

    public int? DenInstInterno { get; set; }

    public int? DenInstRtInterno { get; set; }

    public byte? Secuencia { get; set; }

    public DateOnly? Fecha { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Monto { get; set; }

    public string? Factura { get; set; }
}
