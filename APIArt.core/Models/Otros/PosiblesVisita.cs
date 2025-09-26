using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PosiblesVisita
{
    public int Interno { get; set; }

    public string? Origen { get; set; }

    public double? Cuitempresa { get; set; }

    public int? EstablecimientoNumero { get; set; }

    public DateTime? FormOriginalFecha { get; set; }

    public short? Decreto { get; set; }

    public int? Item { get; set; }

    public DateTime? RegularizEmplFecha { get; set; }

    public short? Motivo { get; set; }

    public DateTime? DesdeFecha { get; set; }

    public DateTime? HastaFecha { get; set; }

    public int? Prioridad { get; set; }

    public int? PreventorInterno { get; set; }

    public DateTime? AsignadaFecha { get; set; }

    public DateTime? RealizadaFecha { get; set; }

    public string? CumplimientoItem { get; set; }

    public DateTime? InformeFecha { get; set; }

    public string? InfromeEstado { get; set; }

    public DateTime? InformeNoRealizadaFecha { get; set; }

    public string? InformeNoRealizadaEstado { get; set; }

    public DateTime? InformeIncumplimientoItemFecha { get; set; }

    public string? InformeIncumplimientoItemEstado { get; set; }

    public string? Observaciones { get; set; }

    public string? Estado { get; set; }

    public DateTime? EstadoFecha { get; set; }

    public int? UsuarioInterno { get; set; }
}
