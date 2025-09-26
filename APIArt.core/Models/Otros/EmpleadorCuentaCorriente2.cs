using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class EmpleadorCuentaCorriente2
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Periodo { get; set; }

    public short? Rectificativa { get; set; }

    public int? CantEmpleados { get; set; }

    public decimal? RemuneracionTotal { get; set; }

    public decimal? RemuneracionR { get; set; }

    public decimal? RemImporte { get; set; }

    public decimal? Sueldo { get; set; }

    public decimal? Sac { get; set; }

    public decimal? HsExtras { get; set; }

    public decimal? ZonaDesfavorable { get; set; }

    public decimal? VacacionesAdelanto { get; set; }

    public decimal? DiasTrabajados { get; set; }

    public decimal? Adicionales { get; set; }

    public decimal? Premios { get; set; }

    public decimal? NoRemunerativo { get; set; }

    public short? DeterminativaRectificativa { get; set; }

    public decimal? DeterminativaAlicuota { get; set; }

    public decimal? DeterminativaCuotaFija { get; set; }

    public decimal? DeterminativaPagoTotal { get; set; }

    public int? DeterminativaCantEmpl { get; set; }

    public decimal? DeterminativaTotRemImpo { get; set; }

    public decimal? TransferenciaImporte { get; set; }
}
