using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccPuestoAfectado
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? PuestoInterno { get; set; }

    public int? IdPuestoAfectado { get; set; }

    public int? IdPuesto { get; set; }

    public string? DescripcionActividad { get; set; }

    public bool? InformaSobreRiesgos { get; set; }

    public bool? CapacitacionSobreRiesgos { get; set; }

    public bool? EntregaElementosDeProteccion { get; set; }

    public string? DescripcionEstudios { get; set; }

    public bool? LicenciaEspecial { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public int? SvccPueCiuo { get; set; }

    public string? SvccPueNombre { get; set; }
}
