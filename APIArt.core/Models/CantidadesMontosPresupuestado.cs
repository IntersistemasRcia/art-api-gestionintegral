using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CantidadesMontosPresupuestado
{
    public int Interno { get; set; }

    public byte? Formulario { get; set; }

    public short? Anio { get; set; }

    public byte? Periodo { get; set; }

    public int? CantidadPreventoresDependientes { get; set; }

    public int? CantidadPreventoresContratados { get; set; }

    public int? MontoVisitas { get; set; }

    public int? CantidadPrestadoresExamenesMedicos { get; set; }

    public int? MontoExamenesMedicos { get; set; }

    public int? MontoCapacitacion { get; set; }

    public string? Observacion { get; set; }

    public DateTime? Alta { get; set; }

    public DateTime? Modificacion { get; set; }
}
