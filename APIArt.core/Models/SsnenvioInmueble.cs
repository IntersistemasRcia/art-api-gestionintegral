using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioInmueble
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Moneda { get; set; }

    public string? Destino { get; set; }

    public string? CodigoAfectacion { get; set; }

    public int? SsninmInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public string? NumeroCatastral { get; set; }

    public string? UnidadFuncional { get; set; }

    public string? Calle { get; set; }

    public string? Numero { get; set; }

    public string? PisoDepto { get; set; }

    public string? CodigoPostal { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public DateOnly? FechaEscritura { get; set; }

    public int? SsnmonInterno { get; set; }

    public decimal? PrecioAdquisicion { get; set; }

    public DateOnly? FechaTasacion { get; set; }

    public decimal? ValorTasacion { get; set; }

    public int? SsninmDesInterno { get; set; }

    public decimal? ValorOrigen { get; set; }

    public decimal? PrevisionDes { get; set; }

    public decimal? DepAcum { get; set; }

    public int? SsnafeInterno { get; set; }

    public string? NoAdmitido { get; set; }

    public string? Restriccion { get; set; }
}
