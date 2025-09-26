using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class EmpleadorCuentaCorriente
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Periodo { get; set; }

    public short? Rectificativa { get; set; }

    public int? CantEmpleados { get; set; }

    public double? RemuneracionTotal { get; set; }

    public double? RemuneracionR { get; set; }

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

    public short? DeterminativaRectificativa { get; set; }

    public double? DeterminativaAlicuota { get; set; }

    public double? DeterminativaAlicuotaImporte { get; set; }

    public double? DeterminativaCuotaFija { get; set; }

    public double? DeterminativaCuotaFijaImporte { get; set; }

    public double? DeterminativaFondoReserva { get; set; }

    public double? DeterminativaPagoTotal { get; set; }

    public int? DeterminativaCantEmpl { get; set; }

    public decimal? DeterminativaTotRemImpo { get; set; }

    public double? DeterminativaAtransferir { get; set; }

    public decimal? TransferenciaImporte { get; set; }

    public double? Transferencia312Total { get; set; }

    public int? ObligacionSecuencia { get; set; }

    public bool? EsPresunta { get; set; }

    public int? ObligacionNumero { get; set; }

    public DateOnly? ProcesoFecha { get; set; }

    public int? IdArchivo { get; set; }
}
