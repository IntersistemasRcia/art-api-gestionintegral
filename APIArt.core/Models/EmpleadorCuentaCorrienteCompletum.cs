using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class EmpleadorCuentaCorrienteCompletum
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Periodo { get; set; }

    public double? ObligacionNumero { get; set; }

    public short? ObligacionSecuencia { get; set; }

    public byte? Rectificativa { get; set; }

    public int? PresuntaInterno { get; set; }

    public int? CantEmpleados { get; set; }

    public double? RemuneracionTotal { get; set; }

    public double? RemuneracionR { get; set; }

    public DateOnly? ProcesoFecha { get; set; }

    public double? RemImporte { get; set; }

    public double? Sueldo { get; set; }

    public double? Sac { get; set; }

    public double? HsExtras { get; set; }

    public double? ZonaDesfavorable { get; set; }

    public double? VacacionesAdelanto { get; set; }

    public double? DiasTrabajados { get; set; }

    public double? Adicionales { get; set; }

    public double? Premios { get; set; }

    public double? NoRemunerativo { get; set; }

    public int? IdArchivo { get; set; }
}
