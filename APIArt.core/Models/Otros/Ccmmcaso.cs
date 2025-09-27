using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Ccmmcaso
{
    public int Interno { get; set; }

    public int NroCaso { get; set; }

    public int DenunciaInterno { get; set; }

    public string? Expediente { get; set; }

    public int? MotivoCodigo { get; set; }

    public int? TipoCodigo { get; set; }

    public int? Estado { get; set; }

    public DateOnly? AltaMedicaFecha { get; set; }

    public DateOnly? DefuncionFecha { get; set; }

    public DateOnly? InicioFecha { get; set; }

    public DateTime? IngresoFechaHora { get; set; }

    public DateTime? UltimaModificacionFechaHora { get; set; }

    public string? HonLetrApellidoNombre { get; set; }

    public double? HonLetrCuil { get; set; }

    public string? HonLetrDomicilioElectronico { get; set; }

    public string? HonLetrTelefono { get; set; }

    public double? HonLetrJuridiccionMinPorcentaje { get; set; }

    public double? HonLetrJuridiccionMaxPorcentaje { get; set; }

    public double? HonLetrAcuerdoPorcentaje { get; set; }

    public double? HonLetrImporte { get; set; }

    public DateOnly? HonLetrPagoFecha { get; set; }
}
