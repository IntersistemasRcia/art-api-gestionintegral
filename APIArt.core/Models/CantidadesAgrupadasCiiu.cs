using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CantidadesAgrupadasCiiu
{
    public int Interno { get; set; }

    public byte? Formulario { get; set; }

    public short? Anio { get; set; }

    public byte? Periodo { get; set; }

    public byte? Ciiu1 { get; set; }

    public int? CantidadCuit { get; set; }

    public int? CantidadEstablecimientos { get; set; }

    public int? CantidadTrabajadores { get; set; }

    public int? CantidadVisitas { get; set; }

    public int? CantidadExamenesMedicos { get; set; }

    public int? CantidadCapacitaciones { get; set; }

    public int? CantidadEstablecimientosRar { get; set; }

    public int? CantidadEstablecimientosRgrl { get; set; }

    public int? CantidadEstablecimientosGrupoBasico { get; set; }

    public int? CantidadEstablecimientosConAvisoObra { get; set; }

    public int? CantidadEstablecimientosGrupoPyMes { get; set; }

    public int? CantidadEstablecimientosAltaSiniestralidad { get; set; }

    public string? Observacion { get; set; }

    public DateTime? Alta { get; set; }

    public DateTime? Modificacion { get; set; }
}
