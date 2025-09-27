using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class DinerariaNovedad
{
    public int Interno { get; set; }

    public int? Fecha { get; set; }

    public int? Hora { get; set; }

    public double? Operador { get; set; }

    public int? DinerariaCabeceraInterno { get; set; }

    public string? TipoPrestacion { get; set; }

    public string? TipoResponsabilidad { get; set; }

    public string? Estado { get; set; }

    public decimal? MontoCapital { get; set; }

    public decimal? MontoAdicional { get; set; }

    public decimal? MontoCompensacion { get; set; }

    public decimal? MontoAjustes { get; set; }

    public decimal? MontoIntereses { get; set; }

    public string? OrganismoInterviniente { get; set; }

    public string? ExpedienteNumero { get; set; }

    public decimal? IncapacidadPorcentaje { get; set; }

    public string? IncapacidadGrado { get; set; }

    public decimal? IncapacidadPreexistente { get; set; }

    public int? DerechoHabientes { get; set; }

    public int? FechaCorreoEnvio { get; set; }

    public int? FechaCorreoImposicion { get; set; }

    public int? FechaNotificacionFehaciente { get; set; }

    public int? FechaPuestaDisposicion { get; set; }

    public int? FechaCobro { get; set; }

    public int? FechaNotificacionDictamenteAcuerdo { get; set; }

    public int? FechaPedidoDocumentacionDh { get; set; }

    public int? FechaRecepcionDocumentacion { get; set; }

    public int? FechaConsignacion { get; set; }

    public string? BajaMotivo { get; set; }

    public string? Observaciones { get; set; }
}
