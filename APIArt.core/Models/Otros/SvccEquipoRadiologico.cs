using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccEquipoRadiologico
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdEquipoRadiologico { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public int? IdTipoEquipo { get; set; }

    public int? IdCaracteristicaEquipo { get; set; }

    public int? IdTipoRadiacion { get; set; }

    public string? Actividad { get; set; }

    public string? RadioisotopoFuente { get; set; }

    public int? IdTipoFuente { get; set; }

    public double? PotenciaEquipoKvp { get; set; }

    public double? PotenciaEquipomAp { get; set; }

    public double? PotenciaEquipoMeV { get; set; }

    public bool? ProcesamientoImagenes { get; set; }

    public int? MetodoProcesamiento { get; set; }

    public string? Observaciones { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
