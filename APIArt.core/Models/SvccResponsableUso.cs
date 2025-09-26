using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccResponsableUso
{
    public int Interno { get; set; }

    public int? EquipoRadiologicoInterno { get; set; }

    public int? IdResponsableDeUso { get; set; }

    public double? Cuil { get; set; }

    public string? AutorizacionIndividual { get; set; }

    public string? NroPermisoHabilitante { get; set; }

    public string? MatriculaProfesional { get; set; }

    public DateTime? FechaExpedicion { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
