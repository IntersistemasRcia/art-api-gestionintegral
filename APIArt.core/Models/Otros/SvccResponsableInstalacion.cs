using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccResponsableInstalacion
{
    public int Interno { get; set; }

    public int? EquipoRadiologicoInterno { get; set; }

    public int? IdResponsableDeInstalacion { get; set; }

    public double? Cuil { get; set; }

    public string? NroLicenciaHabilitante { get; set; }

    public string? DomicilioHabilitacion { get; set; }

    public DateTime? FechaExpedicion { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
