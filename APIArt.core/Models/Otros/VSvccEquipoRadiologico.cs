using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccEquipoRadiologico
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

    public string? SrtsvcctteDescripcion { get; set; }

    public string? SrtsvcctceDescripcion { get; set; }

    public string? SrtsvccttrDescripcion { get; set; }

    public string? SrtsvccttfeDescripcion { get; set; }

    public string? SrtsvcctmpiDescripcion { get; set; }

    public int? SvccDosIdDosimetria { get; set; }

    public int? SvccDosCantidadDePersonal { get; set; }

    public int? SvccDosIdTipoDosimetria { get; set; }

    public int? SvccDosIdMetodoDosimetria { get; set; }

    public double? SvccDosCuitResponsable { get; set; }

    public DateOnly? SvccDosFechaInsert { get; set; }

    public string? RefSvcctipDosDescripcion { get; set; }

    public string? RefSvccmetDosDescripcion { get; set; }
}
