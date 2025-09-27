using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class FormulariosRardetalle
{
    public int Interno { get; set; }

    public int InternoFormulariosRar { get; set; }

    public double Cuil { get; set; }

    public string Nombre { get; set; } = null!;

    public string SectorTarea { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public byte HorasExposicion { get; set; }

    public DateTime? FechaUltimoExamenMedico { get; set; }

    public int? CodigoAgente { get; set; }

    public DateTime? FechaInicioExposicion { get; set; }

    public DateTime? FechaFinExposicion { get; set; }
}
