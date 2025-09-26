using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioOtrasInversione
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? CodigoAfectacion { get; set; }

    public int? SsnotrInvInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public string? PaisExterior { get; set; }

    public string? NombreEspecie { get; set; }

    public string? EnCustodio { get; set; }

    public string? LibreDisponibilidad { get; set; }

    public string? EmisorGrupoEconomico { get; set; }

    public string? ConCotizacion { get; set; }

    public int? SsnafeInterno { get; set; }

    public decimal? ValorNominal { get; set; }

    public decimal? ValorContable { get; set; }

    public decimal? PevisionDesvalorizacion { get; set; }

    public string? Financiera { get; set; }

    public string? NoAdmitCalculoCobertura { get; set; }

    public string? ExcesoInvSocVinculadas { get; set; }
}
